using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var today = DateTime.UtcNow.Date;

            // Get available slots - FIXED: No TimeSpan ordering in SQL
            var availableSlotsQuery = await _context.AppointmentSlots
                .Where(s => s.SlotDate >= today && s.BookedCount < s.MaxCapacity)
                .OrderBy(s => s.SlotDate)
                .ToListAsync();

            // Sort by StartTime in memory (client-side)
            var availableSlots = availableSlotsQuery.OrderBy(s => s.StartTime).ToList();

            // Get user's bookings
            var myBookings = await _context.AppointmentBookings
                .Include(b => b.Slot)
                .Where(b => b.UserId == userId && b.Status != AppointmentStatus.Cancelled)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            ViewBag.AvailableSlots = availableSlots;
            ViewBag.MyBookings = myBookings;
            ViewBag.Today = today;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int slotId, string purpose)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(purpose))
            {
                TempData["Error"] = "Please provide a purpose for your appointment.";
                return RedirectToAction(nameof(Index));
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var slot = await _context.AppointmentSlots.FindAsync(slotId);

            if (slot == null)
            {
                TempData["Error"] = "Slot not found.";
                return RedirectToAction(nameof(Index));
            }

            if (slot.SlotDate < DateTime.UtcNow.Date)
            {
                TempData["Error"] = "This slot has already passed.";
                return RedirectToAction(nameof(Index));
            }

            if (slot.BookedCount >= slot.MaxCapacity)
            {
                TempData["Error"] = "This slot is fully booked.";
                return RedirectToAction(nameof(Index));
            }

            // Check if user already booked this slot
            var existingBooking = await _context.AppointmentBookings
                .FirstOrDefaultAsync(b => b.SlotId == slotId && b.UserId == userId && b.Status != AppointmentStatus.Cancelled);

            if (existingBooking != null)
            {
                TempData["Error"] = "You have already booked this slot.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var booking = new AppointmentBooking
                {
                    SlotId = slotId,
                    UserId = userId,
                    Purpose = purpose,
                    Status = AppointmentStatus.Pending,
                    BookedAt = DateTime.UtcNow
                };

                _context.AppointmentBookings.Add(booking);
                slot.BookedCount++;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Appointment booked successfully! Please check your appointments for status updates.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Failed to book appointment. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int bookingId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var booking = await _context.AppointmentBookings
                .Include(b => b.Slot)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction(nameof(Index));
            }

            if (booking.Status != AppointmentStatus.Pending && booking.Status != AppointmentStatus.Confirmed)
            {
                TempData["Error"] = "This booking cannot be cancelled.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                booking.Status = AppointmentStatus.Cancelled;
                booking.Slot.BookedCount = Math.Max(0, booking.Slot.BookedCount - 1);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Appointment cancelled successfully.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Failed to cancel appointment.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> MyAppointments()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var bookings = await _context.AppointmentBookings
                .Include(b => b.Slot)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Slot.SlotDate)
                .ThenByDescending(b => b.BookedAt)
                .ToListAsync();

            return View(bookings);
        }
    }
}
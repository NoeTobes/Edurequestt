using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Main view showing all slots and bookings
        public async Task<IActionResult> Index()
        {
            // FIXED: Remove ThenBy on TimeSpan - do ordering in memory
            var slotsQuery = await _context.AppointmentSlots
                .OrderByDescending(s => s.SlotDate)
                .ToListAsync();

            // Sort by StartTime in memory
            var slots = slotsQuery.OrderBy(s => s.StartTime).ToList();

            var bookings = await _context.AppointmentBookings
                .Include(b => b.User)
                .Include(b => b.Slot)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            ViewBag.Slots = slots;
            ViewBag.Bookings = bookings;
            return View();
        }

        // Create new appointment slot
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSlot(DateTime slotDate, TimeSpan startTime, TimeSpan endTime, int maxCapacity, string notes)
        {
            if (slotDate < DateTime.UtcNow.Date)
            {
                TempData["Error"] = "Slot date cannot be in the past.";
                return RedirectToAction(nameof(Index));
            }

            if (startTime >= endTime)
            {
                TempData["Error"] = "End time must be after start time.";
                return RedirectToAction(nameof(Index));
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var slot = new AppointmentSlot
            {
                SlotDate = slotDate,
                StartTime = startTime,
                EndTime = endTime,
                MaxCapacity = maxCapacity,
                BookedCount = 0,
                Notes = notes,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.AppointmentSlots.Add(slot);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment slot created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Delete appointment slot
        [HttpPost]
        public async Task<IActionResult> DeleteSlot(int id)
        {
            var slot = await _context.AppointmentSlots
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (slot == null)
            {
                TempData["Error"] = "Slot not found.";
                return RedirectToAction(nameof(Index));
            }

            var activeBookings = slot.Bookings.Any(b => b.Status == AppointmentStatus.Pending || b.Status == AppointmentStatus.Confirmed);
            if (activeBookings)
            {
                TempData["Error"] = "Cannot delete slot with active bookings.";
                return RedirectToAction(nameof(Index));
            }

            _context.AppointmentSlots.Remove(slot);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Slot deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Update booking status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBooking(int id, AppointmentStatus status, string notes)
        {
            var booking = await _context.AppointmentBookings
                .Include(b => b.Slot)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction(nameof(Index));
            }

            // If cancelling, restore slot capacity
            if (status == AppointmentStatus.Cancelled &&
                (booking.Status == AppointmentStatus.Pending || booking.Status == AppointmentStatus.Confirmed))
            {
                booking.Slot.BookedCount = Math.Max(0, booking.Slot.BookedCount - 1);
            }

            booking.Status = status;
            booking.Notes = notes;
            await _context.SaveChangesAsync();

            // Send notification to student
            var notification = new Notification
            {
                UserId = booking.UserId,
                Message = $"Your appointment on {booking.Slot.SlotDate:MMM dd, yyyy} at {booking.Slot.StartTime:hh\\:mm tt} has been updated to <strong>{status}</strong>.",
                Link = "/Appointment/MyAppointments",
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
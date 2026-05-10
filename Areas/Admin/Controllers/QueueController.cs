using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class QueueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QueueController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Main queue management view
        public async Task<IActionResult> Index()
        {
            var today = DateTime.UtcNow.Date;

            var tickets = await _context.QueueTickets
                .Include(q => q.User)
                .Where(q => q.TicketDate == today)
                .OrderBy(q => q.Status == QueueStatus.Serving ? 1 : q.Status == QueueStatus.Waiting ? 2 : 3)
                .ThenBy(q => q.QueueNumber)
                .ToListAsync();

            var stats = new
            {
                Total = tickets.Count,
                Waiting = tickets.Count(q => q.Status == QueueStatus.Waiting),
                Serving = tickets.Count(q => q.Status == QueueStatus.Serving),
                Done = tickets.Count(q => q.Status == QueueStatus.Done),
                Skipped = tickets.Count(q => q.Status == QueueStatus.Skipped),
                Cancelled = tickets.Count(q => q.Status == QueueStatus.Cancelled)
            };

            ViewBag.Stats = stats;
            ViewBag.Tickets = tickets;
            ViewBag.Today = today;
            return View();
        }

        // Call next ticket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CallNext()
        {
            var today = DateTime.UtcNow.Date;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            // Check if there's already a serving ticket
            var servingExists = await _context.QueueTickets
                .AnyAsync(q => q.TicketDate == today && q.Status == QueueStatus.Serving);

            if (servingExists)
            {
                TempData["Error"] = "There is already a serving ticket. Complete or skip it first.";
                return RedirectToAction(nameof(Index));
            }

            // Get next waiting ticket
            var nextTicket = await _context.QueueTickets
                .Where(q => q.TicketDate == today && q.Status == QueueStatus.Waiting)
                .OrderBy(q => q.QueueNumber)
                .FirstOrDefaultAsync();

            if (nextTicket == null)
            {
                TempData["Error"] = "No waiting tickets to call.";
                return RedirectToAction(nameof(Index));
            }

            nextTicket.Status = QueueStatus.Serving;
            nextTicket.CalledAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Update office pulse
            await UpdateOfficePulse(today, userId);

            TempData["Success"] = $"Queue #{nextTicket.QueueNumber} has been called for {nextTicket.User?.FullName}.";
            return RedirectToAction(nameof(Index));
        }

        // Update ticket status (Done, Skipped, Cancel)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTicket(int id, string action)
        {
            var today = DateTime.UtcNow.Date;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var ticket = await _context.QueueTickets
                .Include(q => q.User)
                .FirstOrDefaultAsync(q => q.Id == id && q.TicketDate == today);

            if (ticket == null)
            {
                TempData["Error"] = "Ticket not found.";
                return RedirectToAction(nameof(Index));
            }

            var newStatus = action switch
            {
                "done" => QueueStatus.Done,
                "skip" => QueueStatus.Skipped,
                "cancel" => QueueStatus.Cancelled,
                _ => QueueStatus.Waiting
            };

            ticket.Status = newStatus;
            ticket.CompletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Update office pulse
            await UpdateOfficePulse(today, userId);

            TempData["Success"] = $"Ticket #{ticket.QueueNumber} for {ticket.User?.FullName} marked as {newStatus}.";
            return RedirectToAction(nameof(Index));
        }

        private async Task UpdateOfficePulse(DateTime today, int userId)
        {
            var pulse = await _context.OfficePulses.FirstOrDefaultAsync();
            if (pulse != null)
            {
                var activeCount = await _context.QueueTickets
                    .CountAsync(q => q.TicketDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Serving));
                pulse.QueueCount = activeCount;
                pulse.UpdatedAt = DateTime.UtcNow;
                pulse.UpdatedBy = userId;
                await _context.SaveChangesAsync();
            }
        }
    }
}
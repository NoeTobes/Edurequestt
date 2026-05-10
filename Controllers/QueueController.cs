using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Controllers
{
    public class QueueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QueueController(ApplicationDbContext context)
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

            // Get user's active ticket for today
            var activeTicket = await _context.QueueTickets
                .FirstOrDefaultAsync(q => q.UserId == userId &&
                                          q.TicketDate == today &&
                                          q.Status != QueueStatus.Done &&
                                          q.Status != QueueStatus.Cancelled);

            // Get active queue stats
            var activeQueue = await _context.QueueTickets
                .Where(q => q.TicketDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Serving))
                .OrderBy(q => q.QueueNumber)
                .ToListAsync();

            var currentlyServing = activeQueue.FirstOrDefault(q => q.Status == QueueStatus.Serving);
            var waitingCount = activeQueue.Count(q => q.Status == QueueStatus.Waiting);
            var servingCount = activeQueue.Count(q => q.Status == QueueStatus.Serving);

            // Get office pulse for estimated wait time
            var pulse = await _context.OfficePulses.FirstOrDefaultAsync();
            var estimatedWaitMinutes = (waitingCount + servingCount) * (pulse?.WaitingMinutes ?? 15);

            // Get user's queue history
            var ticketHistory = await _context.QueueTickets
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.TicketDate)
                .ThenByDescending(q => q.QueueNumber)
                .Take(8)
                .ToListAsync();

            // Calculate user's position if waiting
            int? myPosition = null;
            if (activeTicket != null && activeTicket.Status == QueueStatus.Waiting)
            {
                myPosition = await _context.QueueTickets
                    .CountAsync(q => q.TicketDate == today &&
                                    q.Status == QueueStatus.Waiting &&
                                    q.QueueNumber < activeTicket.QueueNumber) + 1;
            }

            ViewBag.ActiveTicket = activeTicket;
            ViewBag.ActiveQueueCount = activeQueue.Count;
            ViewBag.CurrentlyServingNumber = currentlyServing?.QueueNumber;
            ViewBag.WaitingCount = waitingCount;
            ViewBag.EstimatedWaitMinutes = estimatedWaitMinutes;
            ViewBag.MyPosition = myPosition;
            ViewBag.TicketHistory = ticketHistory;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(string purpose)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(purpose))
            {
                TempData["Error"] = "Please enter a purpose for joining the queue.";
                return RedirectToAction(nameof(Index));
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var today = DateTime.UtcNow.Date;

            // Check if user already has a ticket today
            var existingTicket = await _context.QueueTickets
                .FirstOrDefaultAsync(q => q.UserId == userId && q.TicketDate == today);

            if (existingTicket != null)
            {
                TempData["Error"] = "You already have a queue ticket today.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Get next queue number
                var maxNumber = await _context.QueueTickets
                    .Where(q => q.TicketDate == today)
                    .MaxAsync(q => (int?)q.QueueNumber) ?? 0;

                var nextNumber = maxNumber + 1;

                var ticket = new QueueTicket
                {
                    QueueNumber = nextNumber,
                    TicketDate = today,
                    UserId = userId,
                    Purpose = purpose,
                    Status = QueueStatus.Waiting,
                    CreatedAt = DateTime.UtcNow
                };

                _context.QueueTickets.Add(ticket);
                await _context.SaveChangesAsync();

                // Update office pulse queue count
                var pulse = await _context.OfficePulses.FirstOrDefaultAsync();
                if (pulse != null)
                {
                    var activeCount = await _context.QueueTickets
                        .CountAsync(q => q.TicketDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Serving));
                    pulse.QueueCount = activeCount;
                    pulse.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                TempData["Success"] = $"You are now in queue. Your queue number is #{nextNumber}";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Unable to join queue. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelTicket()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var today = DateTime.UtcNow.Date;

            var ticket = await _context.QueueTickets
                .FirstOrDefaultAsync(q => q.UserId == userId &&
                                         q.TicketDate == today &&
                                         q.Status == QueueStatus.Waiting);

            if (ticket == null)
            {
                TempData["Error"] = "No active ticket found to cancel.";
                return RedirectToAction(nameof(Index));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                ticket.Status = QueueStatus.Cancelled;
                ticket.CompletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Update office pulse
                var pulse = await _context.OfficePulses.FirstOrDefaultAsync();
                if (pulse != null)
                {
                    var activeCount = await _context.QueueTickets
                        .CountAsync(q => q.TicketDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Serving));
                    pulse.QueueCount = activeCount;
                    pulse.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                TempData["Success"] = "Your queue ticket has been cancelled.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Unable to cancel ticket.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : BaseAdminController
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.UtcNow.Date;

            // Get office pulse
            var pulse = await _context.OfficePulses.FirstOrDefaultAsync();

            // Get active queue count
            var activeQueueCount = await _context.QueueTickets
                .CountAsync(q => q.TicketDate == today && (q.Status == QueueStatus.Waiting || q.Status == QueueStatus.Serving));

            // Get today's appointments
            var todayAppointments = await _context.AppointmentBookings
                .CountAsync(b => b.Slot.SlotDate == today);

            // Calculate queue percentage
            var queueCapacity = pulse?.QueueCapacity ?? 50;
            var queuePercentage = queueCapacity > 0 ? (activeQueueCount * 100) / queueCapacity : 0;
            var queueLabel = queuePercentage < 40 ? "Low Traffic" : queuePercentage < 70 ? "Moderate Traffic" : "High Traffic";

            // Estimated wait time
            var estimatedWaitMinutes = (activeQueueCount + 1) * (pulse?.WaitingMinutes ?? 15);

            // Get scholarships
            var scholarships = await _context.Scholarships
                .OrderByDescending(s => s.CreatedAt)
                .Take(6)
                .ToListAsync();

            // Get payments and calculate sums in memory
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1);
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            // Check if PaymentTransactionStatus exists, if not, use a simpler approach
            var paymentsThisWeek = await _context.Payments
                .Where(p => p.PaymentDate >= startOfWeek)
                .ToListAsync();
            var revenueThisWeek = paymentsThisWeek.Sum(p => p.Amount);

            var paymentsThisMonth = await _context.Payments
                .Where(p => p.PaymentDate >= startOfMonth)
                .ToListAsync();
            var revenueThisMonth = paymentsThisMonth.Sum(p => p.Amount);

            // Last update text
            var lastUpdate = pulse?.UpdatedAt ?? DateTime.UtcNow;
            var diff = DateTime.UtcNow - lastUpdate;
            var lastUpdatedText = diff.TotalMinutes < 1 ? "just now" :
                                 diff.TotalMinutes < 60 ? $"{Math.Floor(diff.TotalMinutes)} mins ago" :
                                 $"{Math.Floor(diff.TotalHours)} hrs ago";

            ViewBag.ActiveQueueCount = activeQueueCount;
            ViewBag.QueuePercentage = queuePercentage;
            ViewBag.QueueLabel = queueLabel;
            ViewBag.EstimatedWaitMinutes = estimatedWaitMinutes;
            ViewBag.TodayAppointments = todayAppointments;
            ViewBag.LastUpdatedText = lastUpdatedText;
            ViewBag.Scholarships = scholarships;
            ViewBag.RevenueThisWeek = revenueThisWeek;
            ViewBag.RevenueThisMonth = revenueThisMonth;

            return View();
        }
    }
}
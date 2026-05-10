using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using System.Security.Claims;

namespace EdUCRequest.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Get user data
            var user = await _context.Users.FindAsync(userId);

            // Get statistics
            var documentCount = await _context.DocumentRequests.CountAsync(r => r.UserId == userId);
            var applicationCount = await _context.ScholarshipApplications.CountAsync(a => a.UserId == userId);
            var appointmentCount = await _context.AppointmentBookings.CountAsync(b => b.UserId == userId);
            var queueCount = await _context.QueueTickets.CountAsync(q => q.UserId == userId && q.TicketDate == DateTime.UtcNow.Date);

            // Get recent requests
            var recentRequests = await _context.DocumentRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .Take(5)
                .ToListAsync();

            // Set ViewBag data
            ViewBag.FullName = user?.FullName ?? User.Identity.Name;
            ViewBag.StudentId = user?.StudentId ?? User.FindFirst("StudentId")?.Value;
            ViewBag.UserRole = userRole;
            ViewBag.DocumentCount = documentCount;
            ViewBag.ApplicationCount = applicationCount;
            ViewBag.AppointmentCount = appointmentCount;
            ViewBag.QueueCount = queueCount;
            ViewBag.RecentRequests = recentRequests;

            return View();
        }
    }
}
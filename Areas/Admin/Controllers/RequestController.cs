using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.DocumentRequests
                .Include(r => r.User)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, RequestStatus status)
        {
            var request = await _context.DocumentRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = status;
                await _context.SaveChangesAsync();

                // Send notification to student
                var notification = new Notification
                {
                    UserId = request.UserId,
                    Message = $"Your document request (Ref: {request.ReferenceNumber}) has been updated to <strong>{status}</strong>.",
                    Link = "/Document/MyRequests",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Request #{request.ReferenceNumber} updated to {status}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using System.Security.Claims;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AnnouncementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnnouncementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var announcements = await _context.Announcements
                .Include(a => a.CreatedByUser)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return View(announcements);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string Title, string Content)
        {
            // Check if data is received
            Console.WriteLine($"=== DEBUG ===");
            Console.WriteLine($"Title: '{Title}'");
            Console.WriteLine($"Content: '{Content}'");
            Console.WriteLine($"User Identity: {User.Identity?.Name}");
            Console.WriteLine($"Is Authenticated: {User.Identity?.IsAuthenticated}");

            if (string.IsNullOrEmpty(Title))
            {
                TempData["Error"] = "Title is required.";
                Console.WriteLine("ERROR: Title is empty");
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(Content))
            {
                TempData["Error"] = "Content is required.";
                Console.WriteLine("ERROR: Content is empty");
                return RedirectToAction(nameof(Index));
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            Console.WriteLine($"UserId Claim: {userIdClaim?.Value}");

            if (userIdClaim == null)
            {
                TempData["Error"] = "User not found. Please login again.";
                Console.WriteLine("ERROR: UserId claim is null");
                return RedirectToAction(nameof(Index));
            }

            var userId = int.Parse(userIdClaim.Value);
            Console.WriteLine($"UserId: {userId}");

            var announcement = new Announcement
            {
                Title = Title,
                Content = Content,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            Console.WriteLine($"Announcement object created: Title={announcement.Title}");

            _context.Announcements.Add(announcement);
            Console.WriteLine("Added to context");

            try
            {
                int result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChanges result: {result} rows affected");

                if (result > 0)
                {
                    TempData["Success"] = "Announcement posted successfully!";
                    Console.WriteLine("SUCCESS: Announcement saved");
                }
                else
                {
                    TempData["Error"] = "Failed to save announcement. No rows affected.";
                    Console.WriteLine("ERROR: No rows affected");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXCEPTION: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["Error"] = $"Database error: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement != null)
            {
                _context.Announcements.Remove(announcement);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Announcement deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
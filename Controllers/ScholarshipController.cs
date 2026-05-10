using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Controllers
{
    public class ScholarshipController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScholarshipController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Apply()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(string scholarshipType, decimal gwa, decimal familyIncome, string reason)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(scholarshipType))
            {
                TempData["Error"] = "Please select a scholarship type.";
                return RedirectToAction(nameof(Apply));
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var application = new ScholarshipApplication
            {
                UserId = userId,
                ScholarshipType = scholarshipType,
                Gwa = gwa,
                FamilyIncome = familyIncome,
                Reason = reason,
                Status = ScholarshipStatus.UnderReview,
                ApplicationDate = DateTime.UtcNow
            };

            _context.ScholarshipApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Scholarship application submitted successfully!";
            return RedirectToAction(nameof(MyApplications));
        }

        [HttpGet]
        public async Task<IActionResult> MyApplications()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var applications = await _context.ScholarshipApplications
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.ApplicationDate)
                .ToListAsync();

            return View(applications);
        }

        // Admin method to view all applications
        [HttpGet]
        public async Task<IActionResult> AllApplications()
        {
            // Check if user is Admin
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Admin"))
            {
                return RedirectToAction("Login", "Account");
            }

            var applications = await _context.ScholarshipApplications
                .Include(a => a.User)
                .OrderByDescending(a => a.ApplicationDate)
                .ToListAsync();

            return View(applications);
        }

        // Admin method to update application status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ScholarshipStatus status)
        {
            // Check if user is Admin
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Admin"))
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _context.ScholarshipApplications.FindAsync(id);
            if (application == null)
            {
                TempData["Error"] = "Application not found.";
                return RedirectToAction(nameof(AllApplications));
            }

            application.Status = status;
            await _context.SaveChangesAsync();

            // Send notification to student
            var notification = new Notification
            {
                UserId = application.UserId,
                Message = $"Your scholarship application for <strong>{application.ScholarshipType}</strong> has been updated to <strong>{status}</strong>.",
                Link = "/Scholarship/MyApplications",
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Application #{id} status updated to {status}.";
            return RedirectToAction(nameof(AllApplications));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using EdUCRequest.Models.ViewModels;
using System.Security.Claims;


namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ScholarshipsController : BaseAdminController
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ScholarshipsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // View all scholarship applications
        public async Task<IActionResult> Index()
        {
            var applications = await _context.ScholarshipApplications
                .Include(a => a.User)
                .OrderByDescending(a => a.ApplicationDate)
                .ToListAsync();
            return View(applications);
        }

        // Update application status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ScholarshipStatus status)
        {
            var application = await _context.ScholarshipApplications.FindAsync(id);
            if (application != null)
            {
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

                TempData["Success"] = $"Application status updated to {status}";
            }
            return RedirectToAction(nameof(Index));
        }

        // Manage scholarships (list all available scholarships)
        public async Task<IActionResult> Manage()
        {
            var scholarships = await _context.Scholarships
                .Include(s => s.CreatedByUser)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View(scholarships);
        }

        // Create new scholarship
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ScholarshipManageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                string imagePath = null;

                // Handle image upload
                if (model.Image != null && model.Image.Length > 0)
                {
                    var uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "scholarships");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(model.Image.FileName)}";
                    var filePath = Path.Combine(uploadsDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(stream);
                    }

                    imagePath = $"/uploads/scholarships/{fileName}";
                }

                var scholarship = new Scholarship
                {
                    Title = model.Title,
                    Description = model.Description,
                    Requirements = model.Requirements,
                    Benefits = model.Benefits,
                    ImagePath = imagePath,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Scholarships.Add(scholarship);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Scholarship created successfully!";
            }
            else
            {
                TempData["Error"] = "Please fill all required fields.";
            }

            return RedirectToAction(nameof(Manage));
        }

        // Delete scholarship
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var scholarship = await _context.Scholarships.FindAsync(id);
            if (scholarship != null)
            {
                // Delete image file if exists
                if (!string.IsNullOrEmpty(scholarship.ImagePath))
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, scholarship.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                _context.Scholarships.Remove(scholarship);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Scholarship deleted successfully!";
            }
            return RedirectToAction(nameof(Manage));
        }
    }
}
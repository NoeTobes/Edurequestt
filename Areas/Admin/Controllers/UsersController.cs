using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .OrderBy(u => u.Role)
                .ThenByDescending(u => u.CreatedAt)
                .ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Role != UserRole.Admin)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"User '{user.FullName}' has been {(user.IsActive ? "activated" : "deactivated")}.";
            }
            else if (user?.Role == UserRole.Admin)
            {
                TempData["Error"] = "Cannot change status of Admin user.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null && user.Role != UserRole.Admin)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"User '{user.FullName}' has been deleted.";
            }
            else if (user?.Role == UserRole.Admin)
            {
                TempData["Error"] = "Cannot delete Admin user.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
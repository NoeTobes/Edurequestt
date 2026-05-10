using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using BCrypt.Net;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.ViewModels;

namespace EdUCRequest.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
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
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProfileViewModel
            {
                Id = user.Id,
                StudentId = user.StudentId,
                FullName = user.FullName,
                Email = user.Email,
                Course = user.Course,
                YearLevel = user.YearLevel,
                CreatedAt = user.CreatedAt
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var user = await _context.Users.FindAsync(model.Id);

            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if email is already taken by another user
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == model.Email && u.Id != model.Id);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email is already in use by another user.");
                return View("Index", model);
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Course = model.Course;
            user.YearLevel = model.YearLevel;

            await _context.SaveChangesAsync();

            // Update the claims in the cookie
            await UpdateUserClaims(user);

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the errors.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.Users.FindAsync(model.UserId);

            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
            {
                TempData["Error"] = "Current password is incorrect.";
                return RedirectToAction(nameof(Index));
            }

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Password changed successfully! Please login again.";

            // Sign out and redirect to login
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        private async Task UpdateUserClaims(User user)
        {
            var identity = (ClaimsIdentity)User.Identity;
            if (identity == null) return;

            // Update claims
            var nameClaim = identity.FindFirst(ClaimTypes.Name);
            var emailClaim = identity.FindFirst(ClaimTypes.Email);
            var courseClaim = identity.FindFirst("Course");
            var yearLevelClaim = identity.FindFirst("YearLevel");

            if (nameClaim != null) identity.RemoveClaim(nameClaim);
            if (emailClaim != null) identity.RemoveClaim(emailClaim);
            if (courseClaim != null) identity.RemoveClaim(courseClaim);
            if (yearLevelClaim != null) identity.RemoveClaim(yearLevelClaim);

            identity.AddClaim(new Claim(ClaimTypes.Name, user.FullName));
            identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
            identity.AddClaim(new Claim("Course", user.Course));
            identity.AddClaim(new Claim("YearLevel", user.YearLevel.ToString()));

            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        }
    }
}
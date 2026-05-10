using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;

namespace EdUCRequest.Services
{
    public interface IAuthService
    {
        bool IsLoggedIn(HttpContext context);
        bool IsAdmin(HttpContext context);
        User? GetCurrentUser(HttpContext context);
        Task LoginAsync(HttpContext context, User user);
        Task LogoutAsync(HttpContext context);
    }

    public class AuthService : IAuthService
    {
        public bool IsLoggedIn(HttpContext context)
        {
            return context?.User?.Identity?.IsAuthenticated == true;
        }

        public bool IsAdmin(HttpContext context)
        {
            return context?.User?.IsInRole("Admin") == true;
        }

        public User? GetCurrentUser(HttpContext context)
        {
            if (!IsLoggedIn(context)) return null;

            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return null;

            return new User
            {
                Id = int.Parse(userIdClaim.Value),
                FullName = context.User.FindFirst(ClaimTypes.Name)?.Value ?? "",
                Email = context.User.FindFirst(ClaimTypes.Email)?.Value ?? "",
                StudentId = context.User.FindFirst("StudentId")?.Value ?? "",
                Course = context.User.FindFirst("Course")?.Value ?? "",
                YearLevel = int.Parse(context.User.FindFirst("YearLevel")?.Value ?? "1"),
                Role = context.User.FindFirst(ClaimTypes.Role)?.Value == "Admin" ? UserRole.Admin : UserRole.Student
            };
        }

        public async Task LoginAsync(HttpContext context, User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("StudentId", user.StudentId),
                new Claim("Course", user.Course),
                new Claim("YearLevel", user.YearLevel.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        public async Task LogoutAsync(HttpContext context)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
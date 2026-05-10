using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;
using EdUCRequest.Models.Enums;
using System.Security.Claims;

namespace EdUCRequest.Controllers
{
    public class DocumentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Request()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Request(string documentType, int quantity, string purpose, string paymentMethod)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            // Get price from database (you can set default prices)
            var price = 100.00m; // Default price
            var totalAmount = price * quantity;
            var referenceNumber = $"UC-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

            var request = new DocumentRequest
            {
                UserId = userId,
                DocumentType = documentType,
                Quantity = quantity,
                Purpose = purpose,
                TotalAmount = totalAmount,
                PaymentMethod = paymentMethod,
                ReferenceNumber = referenceNumber,
                PaymentStatus = PaymentStatus.Unpaid,
                Status = RequestStatus.Pending,
                RequestDate = DateTime.UtcNow
            };

            _context.DocumentRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Document request submitted! Reference Number: {referenceNumber}";
            return RedirectToAction(nameof(MyRequests));
        }

        [HttpGet]
        public async Task<IActionResult> MyRequests()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var requests = await _context.DocumentRequests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }
    }
}
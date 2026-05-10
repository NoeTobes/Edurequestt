using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;

namespace EdUCRequest.Controllers
{
    public class AnnouncementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnnouncementController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var announcements = await _context.Announcements
                .Include(a => a.CreatedByUser)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(announcements);
        }
    }
}
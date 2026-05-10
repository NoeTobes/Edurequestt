using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LiveChatController : BaseAdminController
    {
        private readonly ApplicationDbContext _context;

        public LiveChatController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var conversations = await _context.ChatConversations
                .Include(c => c.User)
                .OrderByDescending(c => c.LastMessageAt)
                .ToListAsync();
            return View(conversations);
        }
    }
}
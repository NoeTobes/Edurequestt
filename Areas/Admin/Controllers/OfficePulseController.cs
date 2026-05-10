using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EdUCRequest.Data;
using EdUCRequest.Models.Entities;

namespace EdUCRequest.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OfficePulseController : BaseAdminController
    {
        private readonly ApplicationDbContext _context;

        public OfficePulseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pulse = await _context.OfficePulses.FirstOrDefaultAsync();
            if (pulse == null)
            {
                pulse = new OfficePulse();
                _context.OfficePulses.Add(pulse);
                await _context.SaveChangesAsync();
            }
            return View(pulse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(OfficePulse model)
        {
            var pulse = await _context.OfficePulses.FindAsync(1);
            if (pulse != null)
            {
                pulse.IsOnline = model.IsOnline;
                pulse.IsOpen = model.IsOpen;
                pulse.OfficeHours = model.OfficeHours;
                pulse.QueueCapacity = model.QueueCapacity;
                pulse.WaitingMinutes = model.WaitingMinutes;
                pulse.AppointmentSlots = model.AppointmentSlots;
                pulse.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Office Pulse updated successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
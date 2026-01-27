using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;

namespace EISAdvisors.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public MessagesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var items = await _db.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var m = await _db.ContactMessages.FindAsync(id);
            if (m == null) return NotFound();
            return View(m);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.ContactMessages.FindAsync(id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _db.ContactMessages.FindAsync(id);
            if (m != null) { _db.ContactMessages.Remove(m); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}

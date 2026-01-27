using Microsoft.AspNetCore.Mvc;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ContactController(ApplicationDbContext db) => _db = db;

        [HttpGet] public IActionResult Index() => View(new ContactMessage());

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactMessage model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.ContactMessages.Add(model);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Thanks! Your message was received.";
            return RedirectToAction(nameof(Index));
        }
    }
}

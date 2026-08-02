using Microsoft.AspNetCore.Mvc;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;
using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IPageContentService _content;
        public ContactController(ApplicationDbContext db, IPageContentService content) { _db = db; _content = content; }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Content = await _content.GetPageAsync("Contact");
            return View(new ContactMessage());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Content = await _content.GetPageAsync("Contact");
                return View(model);
            }
            _db.ContactMessages.Add(model);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Thanks! Your message was received.";
            return RedirectToAction(nameof(Index));
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;

namespace EISAdvisors.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                Videos = await _db.Videos.CountAsync(),
                Featured = await _db.Videos.Where(v => v.IsPublished).CountAsync(),
                Messages = await _db.ContactMessages.CountAsync()
            };

            ViewBag.Stats = stats;
            ViewBag.Videos = await _db.Videos.OrderBy(v => v.DisplayOrder).ToListAsync();
            ViewBag.LatestMessages = await _db.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .Take(5).ToListAsync();

            return View();
        }
    }
}

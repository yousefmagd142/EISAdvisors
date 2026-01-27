using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;

namespace EISAdvisors.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var videos = await _db.Videos.Where(v => v.IsPublished).OrderBy(v => v.DisplayOrder).Take(4).ToListAsync();
            return View(videos);
        }

        public IActionResult About() => View();
        public IActionResult Services() => View();
    }
}

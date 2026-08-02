using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;
using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IPageContentService _content;
        public HomeController(ApplicationDbContext db, IPageContentService content) { _db = db; _content = content; }

        public async Task<IActionResult> Index()
        {
            var videos = await _db.Videos.Where(v => v.IsPublished).OrderBy(v => v.DisplayOrder).Take(4).ToListAsync();
            var content = await _content.GetPageAsync("Home");
            return View(new HomeIndexViewModel(content, videos));
        }

        public async Task<IActionResult> About()
        {
            var content = await _content.GetPageAsync("About");
            return View(content);
        }

        public async Task<IActionResult> Services()
        {
            var content = await _content.GetPageAsync("Services");
            return View(content);
        }
    }
}

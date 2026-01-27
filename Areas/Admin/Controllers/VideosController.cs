using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Areas.Admin.Controllers
{
    [Area("Admin")][Authorize(Roles = "Admin")]
    public class VideosController : Controller
    {
        private readonly ApplicationDbContext _db;
        public VideosController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index() => View(await _db.Videos.OrderBy(v=>v.DisplayOrder).ToListAsync());
        public IActionResult Create() => View(new Video{ IsPublished=true });

        [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Video model){ if(!ModelState.IsValid) return View(model); _db.Add(model); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
        public async Task<IActionResult> Edit(int id){ var v = await _db.Videos.FindAsync(id); if(v==null) return NotFound(); return View(v); }
        [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Video model){ if(!ModelState.IsValid) return View(model); _db.Update(model); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
        public async Task<IActionResult> Delete(int id){ var v = await _db.Videos.FindAsync(id); if(v==null) return NotFound(); return View(v); }
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id){ var v=await _db.Videos.FindAsync(id); if(v!=null){ _db.Remove(v); await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
    }
}

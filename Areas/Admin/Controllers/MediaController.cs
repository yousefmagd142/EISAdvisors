using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;
using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MediaController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IMediaStorageService _storage;
        private readonly ILogger<MediaController> _logger;

        public MediaController(ApplicationDbContext db, IMediaStorageService storage, ILogger<MediaController> logger)
        {
            _db = db;
            _storage = storage;
            _logger = logger;
        }

        // GET: Admin/Media
        public async Task<IActionResult> Index(string? type = null)
        {
            IQueryable<Media> query = _db.Medias.OrderByDescending(m => m.UploadedDate);

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(m => m.MediaType == type);
            }

            var medias = await query.ToListAsync();
            ViewBag.MediaType = type;
            return View(medias);
        }

        // GET: Admin/Media/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Media/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile file, string description, string mediaType)
        {
            try
            {
                var media = await _storage.SaveFileAsync(file, description);
                _db.Medias.Add(media);
                await _db.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { type = media.MediaType });
            }
            catch (MediaValidationException ex)
            {
                ModelState.AddModelError("file", ex.Message);
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                ModelState.AddModelError("file", "An error occurred while uploading the file. Please try again.");
                return View();
            }
        }

        // GET: Admin/Media/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var media = await _db.Medias.FindAsync(id);
            if (media == null)
            {
                return NotFound();
            }
            return View(media);
        }

        // POST: Admin/Media/Delete
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var media = await _db.Medias.FindAsync(id);
            if (media == null)
            {
                return NotFound();
            }

            try
            {
                _storage.DeleteFile(media);

                _db.Medias.Remove(media);
                await _db.SaveChangesAsync();

                TempData["Success"] = "Media deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media");
                TempData["Error"] = "An error occurred while deleting the media.";
            }

            return RedirectToAction(nameof(Index));
        }

        // AJAX: Get media list for selection
        [HttpGet]
        public async Task<IActionResult> GetMediaList(string type)
        {
            var medias = await _db.Medias
                .Where(m => m.MediaType == type && m.IsActive)
                .OrderByDescending(m => m.UploadedDate)
                .ToListAsync();

            return Json(medias);
        }
    }
}

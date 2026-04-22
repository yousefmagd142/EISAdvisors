//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using EISAdvisors.Web.Data;
//using EISAdvisors.Web.Models;

//namespace EISAdvisors.Web.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    [Authorize(Roles = "Admin")]
//    public class MediaController : Controller
//    {
//        private readonly ApplicationDbContext _db;
//        private readonly IWebHostEnvironment _env;
//        private readonly ILogger<MediaController> _logger;

//        public MediaController(ApplicationDbContext db, IWebHostEnvironment env, ILogger<MediaController> logger)
//        {
//            _db = db;
//            _env = env;
//            _logger = logger;
//        }

//        // GET: Admin/Media
//        public async Task<IActionResult> Index(string? type = null)
//        {
//            IQueryable<Media> query = _db.Medias.OrderByDescending(m => m.UploadedDate);

//            if (!string.IsNullOrEmpty(type))
//            {
//                query = query.Where(m => m.MediaType == type);
//            }

//            var medias = await query.ToListAsync();
//            ViewBag.MediaType = type;
//            return View(medias);
//        }

//        // GET: Admin/Media/Create
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Admin/Media/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(IFormFile file, string description, string mediaType)
//        {
//            if (file == null || file.Length == 0)
//            {
//                ModelState.AddModelError("file", "Please select a file.");
//                return View();
//            }

//            // Validate file type
//            var allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
//            var allowedVideoExtensions = new[] { ".mp4", ".webm", ".avi", ".mov", ".mkv" };
//            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

//            string detectedMediaType = "";
//            bool isValid = false;

//            if (allowedImageExtensions.Contains(fileExtension))
//            {
//                detectedMediaType = "Image";
//                isValid = true;
//            }
//            else if (allowedVideoExtensions.Contains(fileExtension))
//            {
//                detectedMediaType = "Video";
//                isValid = true;
//            }

//            if (!isValid)
//            {
//                ModelState.AddModelError("file", "Invalid file type. Allowed: JPG, PNG, GIF, WebP (images) or MP4, WebM, AVI, MOV, MKV (videos).");
//                return View();
//            }

//            // Validate file size (max 100MB)
//            const long maxFileSize = 100 * 1024 * 1024;
//            if (file.Length > maxFileSize)
//            {
//                ModelState.AddModelError("file", "File size exceeds 100MB limit.");
//                return View();
//            }

//            try
//            {
//                // Create folder structure if it doesn't exist
//                string mediaFolder = detectedMediaType == "Image" ? "images" : "videos";
//                string uploadPath = Path.Combine(_env.WebRootPath, "media", mediaFolder);

//                if (!Directory.Exists(uploadPath))
//                {
//                    Directory.CreateDirectory(uploadPath);
//                }

//                // Generate unique filename
//                string fileName = $"{Guid.NewGuid()}{fileExtension}";
//                string fullPath = Path.Combine(uploadPath, fileName);

//                // Save file
//                using (var stream = new FileStream(fullPath, FileMode.Create))
//                {
//                    await file.CopyToAsync(stream);
//                }

//                // Save to database
//                var media = new Media
//                {
//                    FileName = file.FileName,
//                    FilePath = $"~/media/{mediaFolder}/{fileName}",
//                    MediaType = detectedMediaType,
//                    FileExtension = fileExtension,
//                    FileSizeBytes = file.Length,
//                    Description = description ?? string.Empty,
//                    UploadedDate = DateTime.UtcNow,
//                    IsActive = true
//                };

//                _db.Medias.Add(media);
//                await _db.SaveChangesAsync();

//                return RedirectToAction(nameof(Index), new { type = detectedMediaType });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error uploading file");
//                ModelState.AddModelError("file", "An error occurred while uploading the file. Please try again.");
//                return View();
//            }
//        }

//        // GET: Admin/Media/Delete
//        public async Task<IActionResult> Delete(int id)
//        {
//            var media = await _db.Medias.FindAsync(id);
//            if (media == null)
//            {
//                return NotFound();
//            }
//            return View(media);
//        }

//        // POST: Admin/Media/Delete
//        [HttpPost]
//        [ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var media = await _db.Medias.FindAsync(id);
//            if (media == null)
//            {
//                return NotFound();
//            }

//            try
//            {
//                // Delete physical file
//                string filePath = media.FilePath.Replace("~/", "");
//                string fullPath = Path.Combine(_env.WebRootPath, filePath);

//                if (System.IO.File.Exists(fullPath))
//                {
//                    System.IO.File.Delete(fullPath);
//                }

//                // Delete from database
//                _db.Medias.Remove(media);
//                await _db.SaveChangesAsync();

//                TempData["Success"] = "Media deleted successfully.";
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting media");
//                TempData["Error"] = "An error occurred while deleting the media.";
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // AJAX: Get media list for selection
//        [HttpGet]
//        public async Task<IActionResult> GetMediaList(string type)
//        {
//            var medias = await _db.Medias
//                .Where(m => m.MediaType == type && m.IsActive)
//                .OrderByDescending(m => m.UploadedDate)
//                .ToListAsync();

//            return Json(medias);
//        }
//    }
//}

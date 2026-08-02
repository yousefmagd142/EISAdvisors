using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Areas.Admin.Models;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;
using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PageContentController : Controller
    {
        public static readonly string[] PageKeys =
        {
            "Layout", "Home", "About", "Services", "Contact",
            "Profile", "Training", "Consulting", "Operations", "HR", "Finance", "IT"
        };

        private readonly ApplicationDbContext _db;
        private readonly IMediaStorageService _storage;

        public PageContentController(ApplicationDbContext db, IMediaStorageService storage)
        {
            _db = db;
            _storage = storage;
        }

        // GET: Admin/PageContent
        public IActionResult Index() => View(PageKeys);

        // GET: Admin/PageContent/Edit/Operations
        public async Task<IActionResult> Edit(string pageKey)
        {
            if (string.IsNullOrWhiteSpace(pageKey) || !PageKeys.Contains(pageKey))
                return NotFound();

            var items = await _db.PageContents
                .Include(p => p.Media)
                .Where(p => p.PageKey == pageKey)
                .ToListAsync();

            var vm = new PageContentEditViewModel
            {
                PageKey = pageKey,
                Sections = items
                    .GroupBy(p => p.SectionKey)
                    .OrderBy(g => g.Min(p => p.Id))
                    .Select(g => new SectionGroup
                    {
                        SectionKey = g.Key,
                        Repeatable = PageContentTemplates.RepeatableSections.Contains((pageKey, g.Key)),
                        Items = g.GroupBy(p => p.ItemIndex)
                            .OrderBy(ig => ig.Key)
                            .Select(ig => new ItemGroup { ItemIndex = ig.Key, Fields = ig.OrderBy(f => f.Id).ToList() })
                            .ToList()
                    })
                    .ToList()
            };

            return View(vm);
        }

        // POST: Admin/PageContent/Save
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string pageKey, List<PageContentFieldEdit> Fields)
        {
            var ids = Fields.Select(f => f.Id).ToList();
            var rows = await _db.PageContents.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

            foreach (var f in Fields)
            {
                if (!rows.TryGetValue(f.Id, out var row)) continue;
                row.ValueEn = f.ValueEn ?? string.Empty;
                row.ValueAr = row.ContentType is PageContentType.Text or PageContentType.Html
                    ? f.ValueAr
                    : null;
                row.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Content updated.";
            return RedirectToAction(nameof(Edit), new { pageKey });
        }

        // POST: Admin/PageContent/AddItem
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(string pageKey, string sectionKey)
        {
            var existing = await _db.PageContents
                .Where(p => p.PageKey == pageKey && p.SectionKey == sectionKey)
                .ToListAsync();

            if (existing.Count == 0)
            {
                TempData["Error"] = "Can't add a new item: no existing item in this section to use as a template.";
                return RedirectToAction(nameof(Edit), new { pageKey });
            }

            var templateIndex = existing.Min(p => p.ItemIndex);
            var template = existing.Where(p => p.ItemIndex == templateIndex);
            var newIndex = existing.Max(p => p.ItemIndex) + 1;

            foreach (var f in template)
            {
                _db.PageContents.Add(new PageContent
                {
                    PageKey = pageKey,
                    SectionKey = sectionKey,
                    ItemIndex = newIndex,
                    FieldKey = f.FieldKey,
                    ContentType = f.ContentType,
                    Label = f.Label,
                    ValueEn = string.Empty,
                    ValueAr = null,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Item added.";
            return RedirectToAction(nameof(Edit), new { pageKey });
        }

        // POST: Admin/PageContent/DeleteItem
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(string pageKey, string sectionKey, int itemIndex)
        {
            var rows = await _db.PageContents
                .Where(p => p.PageKey == pageKey && p.SectionKey == sectionKey && p.ItemIndex == itemIndex)
                .ToListAsync();

            _db.PageContents.RemoveRange(rows);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Item deleted.";
            return RedirectToAction(nameof(Edit), new { pageKey });
        }

        // POST: Admin/PageContent/UploadMedia
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadMedia(int fieldId, IFormFile file)
        {
            var row = await _db.PageContents.FindAsync(fieldId);
            if (row == null) return NotFound();

            try
            {
                var media = await _storage.SaveFileAsync(file);
                _db.Medias.Add(media);
                await _db.SaveChangesAsync();

                row.MediaId = media.Id;
                row.ValueEn = media.FilePath;
                row.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                TempData["Success"] = "Media uploaded.";
            }
            catch (MediaValidationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Edit), new { pageKey = row.PageKey });
        }
    }
}

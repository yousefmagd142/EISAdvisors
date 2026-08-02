using System.Globalization;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;

namespace EISAdvisors.Web.Services
{
    public interface IPageContentService
    {
        Task<PageContentViewModel> GetPageAsync(string pageKey);
    }

    public class PageContentService : IPageContentService
    {
        private readonly ApplicationDbContext _db;

        public PageContentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<PageContentViewModel> GetPageAsync(string pageKey)
        {
            var items = await _db.PageContents
                .Include(p => p.Media)
                .Where(p => p.PageKey == pageKey)
                .ToListAsync();

            return new PageContentViewModel(items, CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        }
    }
}

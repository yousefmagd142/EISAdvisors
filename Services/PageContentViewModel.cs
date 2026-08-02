using Microsoft.AspNetCore.Html;
using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Services
{
    /// <summary>Culture-aware read accessor over one page's PageContent rows, for use from Razor views.</summary>
    public class PageContentViewModel
    {
        private readonly List<PageContent> _items;
        private readonly bool _isArabic;

        public PageContentViewModel(List<PageContent> items, string cultureCode)
        {
            _items = items;
            _isArabic = cultureCode.StartsWith("ar", StringComparison.OrdinalIgnoreCase);
        }

        private PageContent? Find(string section, string field, int itemIndex = 0)
            => _items.FirstOrDefault(p => p.SectionKey == section && p.FieldKey == field && p.ItemIndex == itemIndex);

        /// <summary>Localized plain text (falls back to English if no Arabic value is set).</summary>
        public string Text(string section, string field, int itemIndex = 0)
        {
            var item = Find(section, field, itemIndex);
            if (item == null) return string.Empty;
            return _isArabic && !string.IsNullOrWhiteSpace(item.ValueAr) ? item.ValueAr : item.ValueEn;
        }

        /// <summary>Localized HTML fragment, rendered unescaped.</summary>
        public IHtmlContent Html(string section, string field, int itemIndex = 0)
            => new HtmlString(Text(section, field, itemIndex));

        /// <summary>A URL/link value (single shared value, not translated).</summary>
        public string Url(string section, string field, int itemIndex = 0) => Text(section, field, itemIndex);

        /// <summary>Resolves an Image field to its file path — an uploaded Media asset if linked, otherwise the stored path.</summary>
        public string ImageUrl(string section, string field = "Image", int itemIndex = 0)
        {
            var item = Find(section, field, itemIndex);
            if (item == null) return string.Empty;
            var path = item.Media != null ? item.Media.FilePath : item.ValueEn;
            return ResolveAppPath(path);
        }

        /// <summary>
        /// DB-stored asset paths use the app-relative "~/" prefix (as written by seed data and MediaStorageService).
        /// Razor's tag-helper URL resolution only rewrites "~/" for attribute values known at compile time, not
        /// values coming from a C# expression, so it must be resolved here instead. This app is always hosted at
        /// the site root, so stripping the tilde is equivalent to proper resolution.
        /// </summary>
        private static string ResolveAppPath(string path)
            => path.StartsWith("~/", StringComparison.Ordinal) ? path[1..] : path;

        /// <summary>Resolves a Video field to its file path — an uploaded Media asset if linked, otherwise the stored path.</summary>
        public string VideoUrl(string section, string field = "Video", int itemIndex = 0)
            => ImageUrl(section, field, itemIndex);

        /// <summary>Ordered item indexes present in a repeatable section (0 for singleton sections).</summary>
        public IReadOnlyList<int> Items(string section)
            => _items.Where(p => p.SectionKey == section).Select(p => p.ItemIndex).Distinct().OrderBy(i => i).ToList();
    }
}

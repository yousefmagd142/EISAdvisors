using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;

namespace EISAdvisors.Web.Models
{
    public class Video
    {
        public int Id { get; set; }
        [Required, StringLength(120)] public string Title { get; set; } = string.Empty;
        [StringLength(120)] public string? TitleAr { get; set; }
        [Required, Url, Display(Name = "YouTube URL")] public string YouTubeUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; } = 0;
        public bool IsPublished { get; set; } = true;

        public string GetLocalizedTitle()
        {
            var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);
            return isArabic && !string.IsNullOrWhiteSpace(TitleAr) ? TitleAr! : Title;
        }

        public string GetEmbedUrl()
        {
            if (string.IsNullOrWhiteSpace(YouTubeUrl)) return string.Empty;
            try
            {
                var uri = new Uri(YouTubeUrl);
                var host = uri.Host.ToLowerInvariant();
                if (host.Contains("youtu.be")) return $"https://www.youtube.com/embed/{uri.AbsolutePath.Trim('/')}";
                var query = QueryHelpers.ParseQuery(uri.Query);
                if (query.TryGetValue("v", out var id)) return $"https://www.youtube.com/embed/{id.ToString()}";
                return YouTubeUrl;
            }
            catch { return YouTubeUrl; }
        }
    }
}

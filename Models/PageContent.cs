using System.ComponentModel.DataAnnotations;

namespace EISAdvisors.Web.Models
{
    public enum PageContentType
    {
        Text = 0,
        Html = 1,
        Image = 2,
        Video = 3,
        Url = 4
    }

    public class PageContent
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string PageKey { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string SectionKey { get; set; } = string.Empty;

        public int ItemIndex { get; set; } = 0;

        [Required, StringLength(100)]
        public string FieldKey { get; set; } = string.Empty;

        public PageContentType ContentType { get; set; } = PageContentType.Text;

        [Required, StringLength(200)]
        public string Label { get; set; } = string.Empty;

        public string ValueEn { get; set; } = string.Empty;

        public string? ValueAr { get; set; }

        public int? MediaId { get; set; }
        public Media? Media { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

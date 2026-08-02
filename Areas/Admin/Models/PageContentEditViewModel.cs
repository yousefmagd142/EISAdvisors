using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Areas.Admin.Models
{
    public class PageContentEditViewModel
    {
        public string PageKey { get; set; } = string.Empty;
        public List<SectionGroup> Sections { get; set; } = new();
    }

    public class SectionGroup
    {
        public string SectionKey { get; set; } = string.Empty;
        public bool Repeatable { get; set; }
        public List<ItemGroup> Items { get; set; } = new();
    }

    public class ItemGroup
    {
        public int ItemIndex { get; set; }
        public List<PageContent> Fields { get; set; } = new();
    }

    public class PageContentFieldEdit
    {
        public int Id { get; set; }
        public string? ValueEn { get; set; }
        public string? ValueAr { get; set; }
    }
}

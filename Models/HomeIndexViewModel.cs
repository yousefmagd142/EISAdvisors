using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Models
{
    public class HomeIndexViewModel
    {
        public PageContentViewModel Content { get; }
        public List<Video> Videos { get; }

        public HomeIndexViewModel(PageContentViewModel content, List<Video> videos)
        {
            Content = content;
            Videos = videos;
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using EISAdvisors.Web.Services;

namespace EISAdvisors.Web.Controllers
{
    public class PagesController : Controller
    {
        private readonly IPageContentService _content;
        public PagesController(IPageContentService content) => _content = content;

        public async Task<IActionResult> Profile() => View(await _content.GetPageAsync("Profile"));
        public async Task<IActionResult> Training() => View(await _content.GetPageAsync("Training"));
        public async Task<IActionResult> Consulting() => View(await _content.GetPageAsync("Consulting"));
        public async Task<IActionResult> Operations() => View(await _content.GetPageAsync("Operations"));
        public async Task<IActionResult> HR() => View(await _content.GetPageAsync("HR"));
        public async Task<IActionResult> Finance() => View(await _content.GetPageAsync("Finance"));
        public async Task<IActionResult> IT() => View(await _content.GetPageAsync("IT"));
    }
}

using Microsoft.AspNetCore.Mvc;

namespace EISAdvisors.Web.Controllers
{
    public class PagesController : Controller
    {
        public IActionResult Profile() => View();
        public IActionResult Training() => View();
        public IActionResult Consulting() => View();
        public IActionResult Operations() => View();
        public IActionResult HR() => View();
        public IActionResult Finance() => View();
        public IActionResult IT() => View();
    }
}

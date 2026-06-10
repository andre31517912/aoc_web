using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    // News has moved to /Insights. Preserve old URLs with permanent redirects.
    public class NewsController : Controller
    {
        public IActionResult Index() => RedirectPermanent("/Insights");
        public IActionResult Article(string slug) => RedirectPermanent($"/Insights/Article/{slug}");
    }
}

using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            var grouped = SampleData.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .GroupBy(s => s.Category)
                .ToDictionary(g => g.Key, g => g.ToList());
            ViewData["Title"] = "Services";
            return View(grouped);
        }

        public IActionResult Detail(string slug)
        {
            var service = SampleData.Services.FirstOrDefault(s => s.Slug == slug);
            if (service == null) return NotFound();
            ViewBag.Related = SampleData.Services
                .Where(s => s.Category == service.Category && s.Slug != slug && s.IsActive)
                .Take(3).ToList();
            ViewData["Title"] = service.Title;
            return View(service);
        }
    }
}

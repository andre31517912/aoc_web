using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class SolutionsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Solutions";
            return View(SampleData.Solutions.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToList());
        }

        public IActionResult Detail(string slug)
        {
            var sol = SampleData.Solutions.FirstOrDefault(s => s.Slug == slug);
            if (sol == null) return NotFound();
            ViewBag.OtherSolutions = SampleData.Solutions.Where(s => s.Slug != slug && s.IsActive).ToList();
            ViewData["Title"] = sol.Title;
            return View(sol);
        }
    }
}

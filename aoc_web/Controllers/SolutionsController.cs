using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class SolutionsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "I.T. Solutions | Custom Software, Managed IT & Cloud";
            ViewData["Description"] = "Alpha & Omega Computer provides custom software development, QuickBooks consulting, managed IT services, and AWS cloud solutions for businesses in Greater Los Angeles since 1987.";
            return View(SampleData.Solutions.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToList());
        }

        public IActionResult Detail(string slug)
        {
            var sol = SampleData.Solutions.FirstOrDefault(s => s.Slug == slug);
            if (sol == null) return NotFound();
            ViewBag.OtherSolutions = SampleData.Solutions
                .Where(s => s.Slug != slug && s.IsActive).ToList();
            ViewData["Title"] = sol.Title;

            if (slug == "order-process-lite")
                return View("~/Views/Solutions/OrderProcessLite.cshtml", sol);

            if (slug == "inventory-barcode-solution")
                return View("~/Views/Solutions/InventoryBarcode.cshtml", sol);

            return View(sol);
        }
    }
}

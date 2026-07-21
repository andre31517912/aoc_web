using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class SolutionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FoodDistribution()
        {
            return View();
        }

        public IActionResult PackagingTaping()
        {
            return View();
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

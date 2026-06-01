using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "About AOC | Alpha & Omega Computer Since 1987";
            ViewData["Description"] = "Alpha & Omega Computer provides custom software development, QuickBooks consulting, managed IT services, and AWS cloud solutions for businesses in Greater Los Angeles since 1987.";
            return View();
        }

        public IActionResult Reviews()
        {
            ViewData["Title"] = "Client Reviews";
            return View(SampleData.Testimonials.Where(t => t.IsApproved).ToList());
        }
    }
}

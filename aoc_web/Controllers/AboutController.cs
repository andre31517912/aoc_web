using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "About Us";
            return View();
        }

        public IActionResult Reviews()
        {
            ViewData["Title"] = "Client Reviews";
            return View(SampleData.Testimonials.Where(t => t.IsApproved).ToList());
        }
    }
}

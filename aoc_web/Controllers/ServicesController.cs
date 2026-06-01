using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "I.T. Services | Custom Software, Managed IT & Cloud";
            ViewData["Description"] = "AOC IT provides custom software, QuickBooks consulting, managed IT, cloud services, and more for businesses in Greater Los Angeles.";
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

            if (slug == "custom-software-development")
                return View("~/Views/Services/CustomSoftware.cshtml", service);

            if(slug == "managed-it-services")
                return View("~/Views/Services/ManagedIT.cshtml", service);

            if (slug == "amazon-web-services")
                return View("~/Views/Services/CloudAWS.cshtml", service);

            if (slug == "quickbooks-consulting")
                return View("~/Views/Services/QuickBooks.cshtml", service);


            return View(service);
            return View(service);
        }
    }
}

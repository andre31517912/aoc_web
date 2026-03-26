using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class ContactController : Controller
    {
        private readonly IHttpContextAccessor _http;
        public ContactController(IHttpContextAccessor http) => _http = http;

        public IActionResult Index()
        {
            ViewData["Title"] = "Contact Us";
            return View(new ContactSubmission());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(ContactSubmission model)
        {
            if (!ModelState.IsValid) return View("Index", model);
            model.SubmittedAt = DateTime.UtcNow;
            model.IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString();
            // TODO: save to DB via DbContext when Devart feed is configured
            TempData["Success"] = "Thank you! We will be in touch shortly.";
            return RedirectToAction("Index");
        }
    }
}

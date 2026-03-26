using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var vm = new HomeViewModel
            {
                Services = SampleData.Services.Where(s => s.IsActive).OrderBy(s => s.SortOrder).Take(6).ToList(),
                Solutions = SampleData.Solutions.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToList(),
                FeaturedTestimonials = SampleData.Testimonials.Where(t => t.IsApproved && t.IsFeatured).ToList(),
                TechPartners = SampleData.TechPartners.Where(p => p.IsActive).OrderBy(p => p.SortOrder).ToList()
            };
            return View(vm);
        }

        public IActionResult Error() => View();
    }

    public class HomeViewModel
    {
        public List<Service> Services { get; set; } = new();
        public List<Solution> Solutions { get; set; } = new();
        public List<Testimonial> FeaturedTestimonials { get; set; } = new();
        public List<TechPartner> TechPartners { get; set; } = new();
    }
}

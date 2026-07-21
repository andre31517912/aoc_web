using aoc_web.Data;
using aoc_web.Models;
using aoc_web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace aoc_web.Controllers
{
    public class HomeController : Controller
    {
        private readonly AocDbContext _db;
        private readonly ContentBlockService _content;

        public HomeController(
            AocDbContext db,
            ContentBlockService content)
        {
            _db = db;
            _content = content;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "AOC | Business Technology Solutions Since 1987";
            ViewData["Description"] = "Alpha & Omega Computer provides custom software development, QuickBooks consulting, managed IT services, and AWS cloud solutions for businesses in Greater Los Angeles since 1987.";

            var blocks = await _content.GetPageAsync("home");

            var vm = new HomeViewModel
            {
                ContentBlocks = blocks
            };

            // Load from DB, fall back to SampleData if DB is empty
            var dbServices = await _db.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .Take(6)
                .ToListAsync();

            vm.Services = dbServices.Any()
                ? dbServices
                : SampleData.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.SortOrder)
                    .Take(6).ToList();

            var dbSolutions = await _db.Solutions
                .Where(s => s.IsActive)
                .OrderBy(s => s.SortOrder)
                .ToListAsync();

            vm.Solutions = dbSolutions.Any()
                ? dbSolutions
                : SampleData.Solutions
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.SortOrder).ToList();

            var dbTestimonials = await _db.Testimonials
                .Where(t => t.IsApproved && t.IsFeatured)
                .OrderByDescending(t => t.CreatedAt)
                .Take(3)
                .ToListAsync();

            vm.FeaturedTestimonials = dbTestimonials.Any()
                ? dbTestimonials
                : SampleData.Testimonials
                    .Where(t => t.IsApproved && t.IsFeatured).ToList();

            var dbPartners = await _db.TechPartners
                .Where(p => p.IsActive)
                .OrderBy(p => p.SortOrder)
                .ToListAsync();

            vm.TechPartners = dbPartners.Any()
                ? dbPartners
                : SampleData.TechPartners
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.SortOrder).ToList();

            var dbStories = await _db.NewsArticles
                .Where(n => n.IsPublished && n.Category == "Client Story")
                .ToListAsync();
            var sampleStories = SampleData.NewsArticles
                .Where(n => n.IsPublished && n.Category == "Client Story");
            vm.FeaturedClientStory = dbStories
                .Concat(sampleStories)
                .GroupBy(n => n.Slug).Select(g => g.First())
                .OrderByDescending(n => n.PublishedAt)
                .FirstOrDefault();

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
        public NewsArticle? FeaturedClientStory { get; set; }
        public Dictionary<string, string> ContentBlocks { get; set; } = new();

        public string Block(string key)
            => ContentBlocks.TryGetValue(key, out var v) ? v : string.Empty;
    }
}
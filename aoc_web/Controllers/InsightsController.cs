using aoc_web.Data;
using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace aoc_web.Controllers
{
    public class InsightsController : Controller
    {
        private readonly AocDbContext _db;
        public InsightsController(AocDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Insights | News & Client Stories";
            ViewData["Description"] = "News, ideas, and client stories from Alpha & Omega Computer.";
            var fromDb = await _db.NewsArticles.Where(n => n.IsPublished)
                .OrderByDescending(n => n.PublishedAt).ToListAsync();
            var list = fromDb.Any() ? fromDb
                : SampleData.NewsArticles.Where(n => n.IsPublished)
                    .OrderByDescending(n => n.PublishedAt).ToList();
            return View(list);
        }

        public async Task<IActionResult> Article(string slug)
        {
            var article = await _db.NewsArticles.FirstOrDefaultAsync(n => n.Slug == slug && n.IsPublished)
                ?? SampleData.NewsArticles.FirstOrDefault(n => n.Slug == slug && n.IsPublished);
            if (article == null) return NotFound();

            var recentDb = await _db.NewsArticles.Where(n => n.IsPublished && n.Slug != slug)
                .OrderByDescending(n => n.PublishedAt).Take(4).ToListAsync();
            ViewBag.Recent = recentDb.Any() ? recentDb
                : SampleData.NewsArticles.Where(n => n.IsPublished && n.Slug != slug)
                    .OrderByDescending(n => n.PublishedAt).Take(4).ToList();

            ViewData["Title"] = article.Title;
            return View(article);
        }
    }
}

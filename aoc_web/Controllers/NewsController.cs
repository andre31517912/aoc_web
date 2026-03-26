using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;

namespace aoc_web.Controllers
{
    public class NewsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Newsroom";
            return View(SampleData.NewsArticles.Where(n => n.IsPublished)
                .OrderByDescending(n => n.PublishedAt).ToList());
        }

        public IActionResult Article(string slug)
        {
            var article = SampleData.NewsArticles.FirstOrDefault(n => n.Slug == slug && n.IsPublished);
            if (article == null) return NotFound();
            ViewBag.Recent = SampleData.NewsArticles
                .Where(n => n.IsPublished && n.Slug != slug)
                .OrderByDescending(n => n.PublishedAt).Take(4).ToList();
            ViewData["Title"] = article.Title;
            return View(article);
        }
    }
}

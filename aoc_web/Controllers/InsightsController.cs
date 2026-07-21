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

        private static List<NewsArticle> BuiltInArticles() => new()
        {
            new NewsArticle
            {
                Id = 9001,
                Slug = "what-is-aws-cloud-computing",
                Title = "What Is AWS Cloud Computing and Why Businesses Use It",
                Summary = "A practical guide to AWS cloud computing, key benefits, and where it fits for growing businesses.",
                Category = "Blog",
                Author = "Alpha & Omega Computer",
                IsPublished = true,
                PublishedAt = new DateTime(2026, 1, 20),
                Body = @"<p data-i18n=""ins.aws.p1""><strong>AWS (Amazon Web Services)</strong> is a cloud platform that provides on-demand infrastructure, databases, storage, and application services. Instead of buying and maintaining physical servers, businesses can run systems in AWS and scale as needed.</p>
<p data-i18n=""ins.aws.p2""><strong>Why businesses adopt AWS:</strong> lower upfront cost, faster deployment, better backup/recovery options, and stronger operational flexibility when workloads change.</p>
<p data-i18n=""ins.aws.p3""><strong>Where AWS fits:</strong> website hosting, ERP-connected apps, data backups, and modern API services that need reliability without hardware overhead.</p>
<p data-i18n=""ins.aws.p4""><strong>At AOC</strong>, we typically start with an assessment, design a right-sized architecture, then implement migration and ongoing optimization for performance and cost control.</p>"
            },
            new NewsArticle
            {
                Id = 9002,
                Slug = "why-choose-order-process-lite",
                Title = "Why Businesses Choose Order Process Lite (OPL)",
                Summary = "Why OPL helps businesses reduce errors, speed fulfillment, and improve order-to-invoice visibility.",
                Category = "Blog",
                Author = "Alpha & Omega Computer",
                IsPublished = true,
                PublishedAt = new DateTime(2026, 2, 10),
                Body = @"<p data-i18n=""ins.opl.p1""><strong>Finding the right order system is difficult</strong> when your workflow includes inventory checks, picking, packing, shipping, and invoicing across multiple teams.</p>
<p data-i18n=""ins.opl.p2""><strong>Order Process Lite (OPL)</strong> is designed to simplify that flow: cleaner order entry, real-time status visibility, and reduced billing mismatches.</p>
<p data-i18n=""ins.opl.p3""><strong>Teams choose OPL</strong> because it can run as a standalone platform or alongside QuickBooks, making adoption practical without forcing a full system replacement.</p>
<p data-i18n=""ins.opl.p4""><strong>Result:</strong> better operational control, faster fulfillment, and clearer reporting for managers who need accurate numbers every day.</p>"
            },
            new NewsArticle
            {
                Id = 9003,
                Slug = "inventory-management-system-case-overview",
                Title = "Inventory Management System Case Overview",
                Summary = "How AOC approaches barcode-enabled inventory workflows for accuracy, speed, and real-time visibility.",
                Category = "Blog",
                Author = "Alpha & Omega Computer",
                IsPublished = true,
                PublishedAt = new DateTime(2026, 3, 5),
                Body = @"<p data-i18n=""ins.bc.p1""><strong>The AOC Inventory Barcode approach</strong> focuses on real warehouse behavior: receiving, directed picking, scan validation, and instant stock updates.</p>
<p data-i18n=""ins.bc.p2""><strong>With wireless Zebra scanners</strong>, teams reduce manual entry and paper dependency while managers gain immediate operational visibility.</p>
<p data-i18n=""ins.bc.p3""><strong>Integration with accounting platforms</strong> helps keep inventory and order status synchronized, reducing re-entry errors and reporting delays.</p>
<p data-i18n=""ins.bc.p4""><strong>Bottom line:</strong> faster throughput, fewer mistakes, and a workflow that scales as order volume grows.</p>"
            },
        };

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Insights | News & Client Stories";
            ViewData["Description"] = "News, ideas, and client stories from Alpha & Omega Computer.";
            var fromDb = await _db.NewsArticles.Where(n => n.IsPublished).ToListAsync();
            var fromSample = SampleData.NewsArticles.Where(n => n.IsPublished).ToList();
            var builtIn = BuiltInArticles();

            // Merge all published sources and dedupe by slug, preferring DB entries when present.
            var imageMap = fromSample.Where(n => n.ImageUrl != null).ToDictionary(n => n.Slug, n => n.ImageUrl!);
            var list = fromDb
                .Concat(fromSample)
                .Concat(builtIn)
                .Where(n => n.IsPublished)
                .GroupBy(n => n.Slug)
                .Select(g => g.First())
                .OrderByDescending(n => n.PublishedAt)
                .ToList();
            foreach (var a in list)
                if (a.ImageUrl == null && imageMap.TryGetValue(a.Slug, out var url))
                    a.ImageUrl = url;

            return View(list);
        }

        public async Task<IActionResult> Article(string slug)
        {
            var builtIn = BuiltInArticles();
            var article = await _db.NewsArticles.FirstOrDefaultAsync(n => n.Slug == slug && n.IsPublished)
                ?? SampleData.NewsArticles.FirstOrDefault(n => n.Slug == slug && n.IsPublished)
                ?? builtIn.FirstOrDefault(n => n.Slug == slug && n.IsPublished);
            if (article == null) return NotFound();

            var recentDb = await _db.NewsArticles.Where(n => n.IsPublished && n.Slug != slug).ToListAsync();
            var recent = recentDb
                .Concat(SampleData.NewsArticles.Where(n => n.IsPublished && n.Slug != slug))
                .Concat(builtIn.Where(n => n.IsPublished && n.Slug != slug))
                .GroupBy(n => n.Slug)
                .Select(g => g.First())
                .OrderByDescending(n => n.PublishedAt)
                .Take(4)
                .ToList();

            ViewBag.Recent = recent;

            ViewData["Title"] = article.Title;

            if (slug == "built-to-compete-qspac")
                ViewData["og:image"] = "https://aocit.com/images/qspac-lamination.png";

            return View(article);
        }
    }
}

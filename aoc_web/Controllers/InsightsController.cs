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
            new NewsArticle
            {
                Id = 9004,
                Slug = "digitizing-afarm-all-in-one-vendor-solution",
                Title = "Digitizing a Food Distributor: How AOC's All-in-One Solution-Order Process Lite Helped AFARM Survive COVID and Scale Beyond",
                Summary = "How AOC built a complete digitalized vendor solution for AFARM — centralizing orders from every channel, automating imports and exports, and keeping the business running through the toughest economic disruption in a generation.",
                Category = "Client Story",
                Author = "Alpha & Omega Computer",
                IsPublished = true,
                PublishedAt = new DateTime(2026, 6, 15),
                Body = @"<p>In late 2020, after COVID-19 disrupted traditional operations and exposed major roadblocks across the food distribution industry, <strong>AFARM</strong> partnered with AOC to modernize the way their business operated. What began as an urgent need to move beyond manual workflows became a full digital transformation — from the way orders come in, to how inventory is tracked, to the invoices that go out.</p>

<p class=""aoc-eyebrow mt-4"">The Challenge</p>
<h2 class=""fw-bold h3"">Orders from everywhere, accuracy nowhere guaranteed</h2>
<p>Before AOC stepped in, AFARM was juggling orders from multiple disconnected channels. Some came through <strong>Gmail</strong>. Some arrived as <strong>handwritten notes</strong>. Others came in through phone calls or different messaging platforms. Each order had to be manually transcribed, converted into the right units, and matched against inventory — a process that was slow, error-prone, and impossible to scale.</p>
<p>For a food importer, the margin for error is razor-thin. Order the wrong quantity from overseas and you either eat the cost of excess inventory or lose revenue from unfulfilled customer demand. Every miscounted case, every transposed number on a handwritten order, carried real financial consequences.</p>

<blockquote class=""art-summary fst-italic my-4"">AFARM needed a system that could take orders from any source — email, handwritten, portal — and convert them into precise, consolidated import quantities with zero ambiguity.</blockquote>

<p class=""aoc-eyebrow mt-4"">What We Built</p>
<h2 class=""fw-bold h3"">Order Process Lite (OPL): an all-in-one digitalized vendor solution</h2>
<p>AOC designed and built <strong>Order Process Lite (OPL)</strong> as a centralized platform that manages AFARM's entire operation — not just order entry, but the full cycle from customer order to import calculation to invoice generation. OPL became the single source of truth for everything the business does.</p>

<div class=""row g-3 my-3"">
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#128229;</div><h3 class=""h6 fw-bold"">Centralized Order Intake</h3><p class=""small text-muted mb-0"">Orders from Gmail, handwritten documents, the customer portal, and other platforms all flow into one system. No more juggling spreadsheets, email threads, and paper stacks.</p></div></div>
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#128270;</div><h3 class=""h6 fw-bold"">Optical Character Recognition (OCR)</h3><p class=""small text-muted mb-0"">Handwritten and printed orders are digitized automatically using OCR — powered by Microsoft Azure and Dot (open-source). Customers fill out a standard order template, and OPL reads it directly into the system.</p></div></div>
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#128260;</div><h3 class=""h6 fw-bold"">Unit Conversion &amp; Import Consolidation</h3><p class=""small text-muted mb-0"">OPL converts customer order units into consolidated, organized quantities for the importer — ensuring the exact right amount is imported and exported. No over-ordering, no shortfalls, no revenue lost.</p></div></div>
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#128203;</div><h3 class=""h6 fw-bold"">All-in-One Vendor Portal</h3><p class=""small text-muted mb-0"">Order number creation, inventory sync, import management, and invoice generation — all in one platform. Every step from receipt to shipment is tracked and visible.</p></div></div>
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#128722;</div><h3 class=""h6 fw-bold"">Customer-Facing Order Portal</h3><p class=""small text-muted mb-0"">A dedicated selling portal where AFARM's customers submit orders directly. Data flows to an AWS-hosted backend that AOC set up and manages, eliminating phone and email bottlenecks.</p></div></div>
  <div class=""col-sm-6""><div class=""outcome""><div class=""mb-2"" style=""font-size:1.5rem;"">&#9993;&#65039;</div><h3 class=""h6 fw-bold"">Gmail &amp; Platform Automation</h3><p class=""small text-muted mb-0"">Automated ingestion of orders arriving through Gmail and other communication platforms — no manual copy-paste, no missed orders buried in an inbox.</p></div></div>
</div>

<div class=""d-flex flex-wrap gap-2 my-3"">
  <span class=""chip""><span class=""dot""></span>OPL (Custom)</span>
  <span class=""chip""><span class=""dot""></span>OCR — Azure &amp; Dot</span>
  <span class=""chip""><span class=""dot""></span>AWS Infrastructure</span>
  <span class=""chip""><span class=""dot""></span>Gmail Automation</span>
  <span class=""chip""><span class=""dot""></span>Customer Portal</span>
  <span class=""chip""><span class=""dot""></span>Vendor Portal</span>
  <span class=""chip""><span class=""dot""></span>Inventory Sync</span>
  <span class=""chip""><span class=""dot""></span>Import/Export Management</span>
</div>

<p class=""aoc-eyebrow mt-4"">Full Business Coverage</p>
<h2 class=""fw-bold h3"">Not just orders — every aspect of the operation</h2>
<p>OPL wasn't built to solve one problem. AOC supported <strong>every aspect</strong> of AFARM's business through a single integrated platform:</p>

<div class=""row g-0 steps border my-3"">
  <div class=""col-md-4 step p-4 border-end""><span class=""stepn"">01</span><h3 class=""h6 fw-bold mt-2"">Order Processing</h3><p class=""small text-muted mb-0"">Centralized intake from all channels — Gmail, handwritten, portal, phone — with OCR automation and unit conversion built in.</p></div>
  <div class=""col-md-4 step p-4 border-end""><span class=""stepn"">02</span><h3 class=""h6 fw-bold mt-2"">Importing &amp; Exporting</h3><p class=""small text-muted mb-0"">Precise import quantities calculated from consolidated customer orders. Export operations expedited with accurate, system-generated documentation.</p></div>
  <div class=""col-md-4 step p-4""><span class=""stepn"">03</span><h3 class=""h6 fw-bold mt-2"">Accounting &amp; Invoicing</h3><p class=""small text-muted mb-0"">Invoice generation, financial tracking, and accounting integration — all flowing from the same order data, eliminating double-entry and reconciliation headaches.</p></div>
</div>
<div class=""row g-0 steps border border-top-0 my-0"">
  <div class=""col-md-4 step p-4 border-end""><span class=""stepn"">04</span><h3 class=""h6 fw-bold mt-2"">Inventory Sync</h3><p class=""small text-muted mb-0"">Real-time inventory visibility across all product lines, synchronized with incoming orders and outgoing shipments.</p></div>
  <div class=""col-md-4 step p-4 border-end""><span class=""stepn"">05</span><h3 class=""h6 fw-bold mt-2"">Order Sync</h3><p class=""small text-muted mb-0"">Every order — regardless of how it was placed — lives in one system with one status, one history, and one source of truth.</p></div>
  <div class=""col-md-4 step p-4""><span class=""stepn"">06</span><h3 class=""h6 fw-bold mt-2"">Customer &amp; Vendor Portals</h3><p class=""small text-muted mb-0"">Self-service portals for both sides of the transaction — customers place orders, AFARM manages fulfillment — all in one ecosystem.</p></div>
</div>

<p class=""aoc-eyebrow mt-4"">The COVID Test</p>
<h2 class=""fw-bold h3"">When the economic bubble hit, the system held</h2>
<p>When COVID disrupted global supply chains in 2020, food distributors faced unprecedented pressure. Import timelines stretched. Customer demand became unpredictable. Margins tightened. Businesses that relied on manual processes and paper trails struggled to adapt fast enough.</p>
<p>AFARM turned to AOC during this period to build the operational foundation they needed to adapt. With OPL, orders could be centralized, import quantities could be calculated more accurately, customer activity could be tracked, and day-to-day decisions could be made with better visibility. The system did more than help AFARM survive the disruption — it helped them modernize, stabilize, and continue growing in a changing market.</p>

<div class=""roadmap my-4"">
  <p class=""aoc-eyebrow mb-1"">Built in response to the crisis, designed for long-term growth</p>
  <p class=""mb-0 small"" style=""color:var(--aoc-slate);"">AOC began working with AFARM in late 2020, after COVID had already created serious pressure on traditional food distribution operations. Rather than treating digitization as a temporary fix, AOC helped AFARM build a centralized, automated system for managing orders, import calculations, inventory visibility, and invoices. That foundation helped AFARM not only continue operating through uncertainty, but also adopt modern technology as a long-term advantage.</p>
</div>

<p class=""aoc-eyebrow mt-4"">The Difference</p>
<h2 class=""fw-bold h3"">From scattered channels to a single system of record</h2>

<div class=""row g-3 text-center my-3"">
  <div class=""col-md-3""><div class=""outcome""><div class=""fw-bold h5 mb-1"" style=""color:var(--aoc-blue)"">Late 2020</div><div class=""small text-muted"">Partnership began — digitization accelerated after COVID disruption</div></div></div>
  <div class=""col-md-3""><div class=""outcome""><div class=""fw-bold h5 mb-1"" style=""color:var(--aoc-blue)"">100%</div><div class=""small text-muted"">Of order channels consolidated into OPL</div></div></div>
  <div class=""col-md-3""><div class=""outcome""><div class=""fw-bold h5 mb-1"" style=""color:var(--aoc-blue)"">Zero</div><div class=""small text-muted"">Revenue lost to import/export miscalculation</div></div></div>
  <div class=""col-md-3""><div class=""outcome""><div class=""fw-bold h5 mb-1"" style=""color:var(--aoc-blue)"">COVID</div><div class=""small text-muted"">Adapted, modernized, and continued growing through disruption</div></div></div>
</div>

<p>The AFARM partnership demonstrates what AOC's all-in-one digitalized vendor solution looks like in practice: not a single tool, but a complete ecosystem — order intake, OCR automation, unit conversion, import/export management, inventory sync, accounting, and customer-facing portals — all built around one business and engineered to keep it running no matter what the market throws at it.</p>
<p>If your operation is still juggling orders across email, paper, and disconnected systems, <a asp-controller=""Contact"" asp-action=""Index"">talk to our team</a> — we'll show you what a centralized, digitized operation looks like for your business.</p>"
            }
        };

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Insights | News & Client Stories";
            ViewData["Description"] = "News, ideas, and client stories from Alpha & Omega Computer.";
            var fromDb = await _db.NewsArticles.Where(n => n.IsPublished).ToListAsync();
            var fromSample = SampleData.NewsArticles.Where(n => n.IsPublished).ToList();
            var builtIn = BuiltInArticles();

            // Merge all published sources and dedupe by slug, preferring DB entries when present.
            var list = fromDb
                .Concat(fromSample)
                .Concat(builtIn)
                .Where(n => n.IsPublished)
                .GroupBy(n => n.Slug)
                .Select(g => g.First())
                .OrderByDescending(n => n.PublishedAt)
                .ToList();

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
            return View(article);
        }
    }
}

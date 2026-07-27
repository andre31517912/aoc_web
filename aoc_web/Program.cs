using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Devart.Data.MySql.Entity.Configuration;
using Microsoft.EntityFrameworkCore;
using aoc_web.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<aoc_web.Data.AocDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.CommandTimeout(30)
    )
);

builder.Services.AddControllersWithViews();
builder.Services.AddMvc().AddJsonOptions(options =>
    options.JsonSerializerOptions.PropertyNamingPolicy = null);
builder.Services.AddAuthentication("AdminCookie")
    .AddCookie("AdminCookie", o =>
    {
        o.LoginPath        = "/Admin/Login";
        o.AccessDeniedPath = "/Admin/Login";
        o.ExpireTimeSpan   = TimeSpan.FromHours(8);
        o.Cookie.HttpOnly  = true;
    });
builder.Services.AddAuthorization(o =>
    o.AddPolicy("AdminPolicy", p => p.RequireAuthenticatedUser()));
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();
builder.Services.AddScoped<aoc_web.Services.ContentBlockService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<aoc_web.Data.AocDbContext>();
    try
    {
        using var conn = db.Database.GetDbConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'NewsArticles'
  AND COLUMN_NAME = 'Category';";

        var exists = Convert.ToInt32(cmd.ExecuteScalar() ?? 0) > 0;
        if (!exists)
        {
            cmd.CommandText = "ALTER TABLE NewsArticles ADD COLUMN Category VARCHAR(50) NULL;";
            cmd.ExecuteNonQuery();
        }

        var seedArticles = SampleData.NewsArticles
            .Where(n => !string.IsNullOrWhiteSpace(n.Slug))
            .GroupBy(n => n.Slug)
            .Select(g => g.First())
            .ToList();

        if (seedArticles.Count > 0)
        {
            var seedSlugs = seedArticles.Select(n => n.Slug).ToList();
            var existingArticles = db.NewsArticles
                .Where(n => seedSlugs.Contains(n.Slug))
                .ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);

            var utcNow = DateTime.UtcNow;

            foreach (var seed in seedArticles)
            {
                if (existingArticles.TryGetValue(seed.Slug, out var existing))
                {
                    existing.Title = seed.Title;
                    existing.Summary = seed.Summary;
                    existing.Body = seed.Body;
                    existing.Author = seed.Author;
                    existing.Category = seed.Category;
                    existing.PublishedAt = seed.PublishedAt;
                    existing.IsPublished = seed.IsPublished;
                    existing.UpdatedAt = utcNow;
                    continue;
                }

                db.NewsArticles.Add(new NewsArticle
                {
                    Slug = seed.Slug,
                    Title = seed.Title,
                    Summary = seed.Summary,
                    Body = seed.Body,
                    Author = seed.Author,
                    Category = seed.Category,
                    PublishedAt = seed.PublishedAt,
                    IsPublished = seed.IsPublished,
                    CreatedAt = seed.CreatedAt == default ? utcNow : seed.CreatedAt,
                    UpdatedAt = seed.UpdatedAt == default ? utcNow : seed.UpdatedAt
                });
            }

            db.SaveChanges();
        }

        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS ChatLeads (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    SessionId VARCHAR(100) NOT NULL,
    Industry VARCHAR(200) NULL,
    Location VARCHAR(200) NULL,
    Needs VARCHAR(500) NULL,
    CompanyName VARCHAR(200) NULL,
    Email VARCHAR(254) NULL,
    Phone VARCHAR(30) NULL,
    IpAddress VARCHAR(45) NULL,
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL
);";
        cmd.ExecuteNonQuery();

        cmd.CommandText = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ChatLeads' AND COLUMN_NAME='Email';";
        if (Convert.ToInt32(cmd.ExecuteScalar() ?? 0) == 0)
        {
            cmd.CommandText = "ALTER TABLE ChatLeads ADD COLUMN Email VARCHAR(254) NULL, ADD COLUMN Phone VARCHAR(30) NULL;";
            cmd.ExecuteNonQuery();
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Unable to apply startup schema/seed patch.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
                     | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
});
//app.UseHttpsRedirection();  //alb handles this
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("service",  "Services/Detail/{slug}",  new { controller = "Services",  action = "Detail" });
app.MapControllerRoute("solution", "Solutions/Detail/{slug}", new { controller = "Solutions", action = "Detail" });
app.MapControllerRoute("news",     "News/Article/{slug}",     new { controller = "News",      action = "Article" });
app.MapControllerRoute("insights", "Insights/Article/{slug}", new { controller = "Insights",  action = "Article" });
app.MapControllerRoute("default",  "{controller=Home}/{action=Index}/{id?}");

app.MapGet("/sitemap.xml", async (aoc_web.Data.AocDbContext db, HttpContext ctx) =>
{
    var baseUrl = "https://aocit.com";
    var now = DateTime.UtcNow.ToString("yyyy-MM-dd");

    var urls = new List<(string loc, string priority, string changefreq)>
    {
        ("/", "1.0", "weekly"),
        ("/About", "0.7", "monthly"),
        ("/Services", "0.9", "weekly"),
        ("/Solutions", "0.9", "weekly"),
        ("/Insights", "0.8", "weekly"),
        ("/News", "0.7", "weekly"),
        ("/Contact", "0.6", "monthly"),
        ("/About/Reviews", "0.6", "monthly")
    };

    var services = await db.Services.Where(s => s.IsActive).Select(s => s.Slug).ToListAsync();
    foreach (var slug in services)
        urls.Add(($"/Services/Detail/{slug}", "0.8", "monthly"));

    var solutions = await db.Solutions.Where(s => s.IsActive).Select(s => s.Slug).ToListAsync();
    foreach (var slug in solutions)
        urls.Add(($"/Solutions/Detail/{slug}", "0.8", "monthly"));

    var articles = await db.NewsArticles.Where(a => a.IsPublished).Select(a => a.Slug).ToListAsync();
    foreach (var slug in articles)
    {
        urls.Add(($"/Insights/Article/{slug}", "0.7", "monthly"));
        urls.Add(($"/News/Article/{slug}", "0.6", "monthly"));
    }

    var sb = new System.Text.StringBuilder();
    sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
    sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
    foreach (var (loc, priority, changefreq) in urls)
    {
        sb.AppendLine("  <url>");
        sb.AppendLine($"    <loc>{baseUrl}{loc}</loc>");
        sb.AppendLine($"    <lastmod>{now}</lastmod>");
        sb.AppendLine($"    <changefreq>{changefreq}</changefreq>");
        sb.AppendLine($"    <priority>{priority}</priority>");
        sb.AppendLine("  </url>");
    }
    sb.AppendLine("</urlset>");

    ctx.Response.ContentType = "application/xml; charset=utf-8";
    await ctx.Response.WriteAsync(sb.ToString());
});

app.Run();

using Kendo.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Devart.Data.MySql.Entity.Configuration;
using Microsoft.EntityFrameworkCore;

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
builder.Services.AddKendo(x => { x.DeferToScriptFiles = true; });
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
builder.Services.AddScoped<aoc_web.Services.ContentBlockService>();

var app = builder.Build();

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
app.UseMiddleware<KendoDeferredScriptsMiddleware>();

app.MapControllerRoute("service",  "Services/Detail/{slug}",  new { controller = "Services",  action = "Detail" });
app.MapControllerRoute("solution", "Solutions/Detail/{slug}", new { controller = "Solutions", action = "Detail" });
app.MapControllerRoute("news",     "News/Article/{slug}",     new { controller = "News",      action = "Article" });
app.MapControllerRoute("default",  "{controller=Home}/{action=Index}/{id?}");

app.Run();

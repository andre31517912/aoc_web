using aoc_web.Models;
using Amazon;
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace aoc_web.Controllers
{
    public class ContactController : Controller
    {
        private readonly IHttpContextAccessor _http;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _config;

        public ContactController(
            IHttpContextAccessor http,
            IMemoryCache cache,
            IConfiguration config)
        {
            _http = http;
            _cache = cache;
            _config = config;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Contact AOC IT | Free Consultation | Los Angeles";
            ViewData["Description"] = "AOC IT provides custom software, QuickBooks consulting, managed IT, cloud services, and more for businesses in Greater Los Angeles.";
            return View(new ContactSubmission());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(
            ContactSubmission model,
            string Website = "",
            long FormLoadTime = 0)
        {
            // Honeypot check
            if (!string.IsNullOrEmpty(Website))
                return RedirectToAction("Index");

            // Minimum time check
            var elapsed = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - FormLoadTime;
            if (FormLoadTime > 0 && elapsed < 3)
                return RedirectToAction("Index");

            // Rate limit — max 3 per IP per hour
            var ip = _http.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var key = $"contact_submit_{ip}";
            var count = _cache.GetOrCreate(key, e =>
            {
                e.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return 0;
            });

            if (count >= 3)
            {
                TempData["Error"] = "Too many submissions. Please try again later.";
                return RedirectToAction("Index");
            }

            _cache.Set(key, count + 1, TimeSpan.FromHours(1));

            if (!ModelState.IsValid)
                return View("Index", model);

            model.SubmittedAt = DateTime.UtcNow;
            model.IpAddress = ip;

            // Send via AWS SES API v2
            try
            {
                var cfg = _config.GetSection("Email");
                var awsCfg = _config.GetSection("AWS");
                var fromAddr = cfg["FromAddress"] ?? "";
                var fromName = cfg["FromName"] ?? "AOC Website";
                var toAddr = cfg["ToAddress"] ?? "";
                var accessKey = awsCfg["AccessKey"] ?? "";
                var secretKey = awsCfg["SecretKey"] ?? "";
                var region = awsCfg["Region"] ?? "us-east-1";

                var sesClient = new AmazonSimpleEmailServiceV2Client(
                    accessKey,
                    secretKey,
                    RegionEndpoint.GetBySystemName(region)
                );

                var htmlBody =
                    $"<table style='font-family:sans-serif;font-size:14px;border-collapse:collapse;width:100%;max-width:600px;'>" +
                    $"<tr><td colspan='2' style='background:#1D4ED8;color:#fff;padding:16px 20px;font-size:18px;font-weight:bold;'>New Contact Form Submission</td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;width:120px;border-bottom:1px solid #eee;'>Name</td><td style='padding:10px 20px;border-bottom:1px solid #eee;'>{model.FullName}</td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;border-bottom:1px solid #eee;'>Email</td><td style='padding:10px 20px;border-bottom:1px solid #eee;'><a href='mailto:{model.Email}'>{model.Email}</a></td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;border-bottom:1px solid #eee;'>Phone</td><td style='padding:10px 20px;border-bottom:1px solid #eee;'>{model.Phone ?? "—"}</td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;border-bottom:1px solid #eee;'>Company</td><td style='padding:10px 20px;border-bottom:1px solid #eee;'>{model.Company ?? "—"}</td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;border-bottom:1px solid #eee;'>Subject</td><td style='padding:10px 20px;border-bottom:1px solid #eee;'>{model.Subject ?? "—"}</td></tr>" +
                    $"<tr><td style='padding:10px 20px;font-weight:bold;vertical-align:top;'>Message</td><td style='padding:10px 20px;white-space:pre-wrap;'>{model.Message}</td></tr>" +
                    $"<tr><td colspan='2' style='padding:10px 20px;background:#f9fafb;color:#6b7280;font-size:12px;border-top:1px solid #eee;'>" +
                    $"Submitted: {model.SubmittedAt:f} UTC &nbsp;|&nbsp; IP: {model.IpAddress}</td></tr>" +
                    $"</table>";

                var request = new SendEmailRequest
                {
                    FromEmailAddress = $"{fromName} <{fromAddr}>",
                    Destination = new Destination
                    {
                        ToAddresses = new List<string> { toAddr }
                    },
                    ReplyToAddresses = new List<string> { model.Email },
                    Content = new EmailContent
                    {
                        Simple = new Message
                        {
                            Subject = new Content
                            {
                                Data = $"New contact: {model.Subject ?? "General inquiry"} — {model.FullName}",
                                Charset = "UTF-8"
                            },
                            Body = new Body
                            {
                                Html = new Content
                                {
                                    Data = htmlBody,
                                    Charset = "UTF-8"
                                },
                                Text = new Content
                                {
                                    Data = $"Name: {model.FullName}\n" +
                                              $"Email: {model.Email}\n" +
                                              $"Phone: {model.Phone ?? "—"}\n" +
                                              $"Company: {model.Company ?? "—"}\n" +
                                              $"Subject: {model.Subject ?? "—"}\n\n" +
                                              $"Message:\n{model.Message}\n\n" +
                                              $"Submitted: {model.SubmittedAt:f} UTC\n" +
                                              $"IP: {model.IpAddress}",
                                    Charset = "UTF-8"
                                }
                            }
                        }
                    }
                };

                await sesClient.SendEmailAsync(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SES send failed: {ex.Message}");
            }

            TempData["Success"] = "Thank you! We will be in touch shortly.";
            return RedirectToAction("Index");
        }
    }
}
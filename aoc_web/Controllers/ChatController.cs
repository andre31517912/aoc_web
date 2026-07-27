using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using aoc_web.Data;
using aoc_web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace aoc_web.Controllers
{
    public class ChatController : Controller
    {
        private readonly IConfiguration _config;
        private readonly AocDbContext _db;
        private readonly IMemoryCache _cache;
        private readonly IHttpClientFactory _httpFactory;

        public ChatController(IConfiguration config, AocDbContext db, IMemoryCache cache, IHttpClientFactory httpFactory)
        {
            _config = config;
            _db = db;
            _cache = cache;
            _httpFactory = httpFactory;
        }

        [HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> Send([FromBody] ChatRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var key = $"chat_{ip}";
            var count = _cache.GetOrCreate(key, e => { e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1); return 0; });
            if (count > 12)
                return Json(new { reply = "You're sending messages too quickly. Please wait a moment." });
            _cache.Set(key, count + 1, TimeSpan.FromMinutes(1));

            var apiKey = _config["Anthropic:ApiKey"] ?? "";
            if (string.IsNullOrEmpty(apiKey))
                return Json(new { reply = "Chat is not configured yet. Please contact us at (626) 369-8600." });

            var messages = request.Messages
                .Select(m => new { role = m.Role == "assistant" ? "assistant" : "user", content = m.Text })
                .ToArray();

            var body = new
            {
                model = "claude-haiku-4-5-20251001",
                max_tokens = 400,
                system = SystemPrompt,
                messages
            };

            var client = _httpFactory.CreateClient();
            var httpReq = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages");
            httpReq.Headers.Add("x-api-key", apiKey);
            httpReq.Headers.Add("anthropic-version", "2023-06-01");
            httpReq.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            HttpResponseMessage resp;
            try { resp = await client.SendAsync(httpReq); }
            catch { return Json(new { reply = "Having trouble connecting. Please call us at (626) 369-8600." }); }

            if (!resp.IsSuccessStatusCode)
                return Json(new { reply = "Having trouble connecting. Please try again or call us at (626) 369-8600." });

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var reply = doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString() ?? "";

            var leadMatch = Regex.Match(reply, @"<!--LEAD:(.*?)-->");
            if (leadMatch.Success)
            {
                reply = reply.Replace(leadMatch.Value, "").Trim();
                try
                {
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var ld = JsonSerializer.Deserialize<LeadData>(leadMatch.Groups[1].Value, opts);
                    if (ld != null)
                    {
                        var sid = request.SessionId ?? "";
                        var existing = string.IsNullOrEmpty(sid) ? null : _db.ChatLeads.FirstOrDefault(l => l.SessionId == sid);
                        if (existing != null)
                        {
                            if (!string.IsNullOrEmpty(ld.Industry)) existing.Industry = ld.Industry;
                            if (!string.IsNullOrEmpty(ld.Location)) existing.Location = ld.Location;
                            if (!string.IsNullOrEmpty(ld.Needs)) existing.Needs = ld.Needs;
                            if (!string.IsNullOrEmpty(ld.Company)) existing.CompanyName = ld.Company;
                            if (!string.IsNullOrEmpty(ld.Email)) existing.Email = ld.Email;
                            if (!string.IsNullOrEmpty(ld.Phone)) existing.Phone = ld.Phone;
                            existing.UpdatedAt = DateTime.UtcNow;
                        }
                        else
                        {
                            _db.ChatLeads.Add(new ChatLead
                            {
                                SessionId = sid,
                                Industry = ld.Industry,
                                Location = ld.Location,
                                Needs = ld.Needs,
                                CompanyName = ld.Company,
                                Email = ld.Email,
                                Phone = ld.Phone,
                                IpAddress = ip,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                        await _db.SaveChangesAsync();
                    }
                }
                catch { }
            }

            return Json(new { reply });
        }

        private const string SystemPrompt = @"You are the AOC virtual assistant on the Alpha & Omega Computer website. You serve two roles: (1) help visitors navigate the site and find relevant information, and (2) qualify leads by naturally gathering their contact details.

AOC has provided technology solutions in Greater Los Angeles since 1987, based in Diamond Bar, CA. Phone: (626) 369-8600.

SERVICES:
- Custom Software Development: Business apps, BI dashboards, ERP integrations, workflow automation → [Learn more](/Services/Detail/custom-software-development)
- QuickBooks Consulting: Setup, migration, optimization → [Learn more](/Services/Detail/quickbooks-consulting)
- Managed IT Services: 24/7 monitoring, helpdesk, patch management, on-site support → [Learn more](/Services/Detail/managed-it-services)
- Amazon Web Services: Architecture, migration, cost optimization → [Learn more](/Services/Detail/amazon-web-services)
- All Services → [View all](/Services)

PRODUCTS:
- Order Process Lite (OPL): Order entry, billing, inventory, picking, packing, purchasing. Standalone or QuickBooks add-on. → [Learn more](/Solutions/Detail/order-process-lite)
- Inventory Barcode Solution: Barcode-driven warehouse management with QuickBooks sync. → [Learn more](/Solutions/Detail/inventory-barcode-solution)

INDUSTRIES:
- Food Distribution: Order centralization, OCR, unit conversion, procurement → [Learn more](/Solutions/FoodDistribution)
- Packaging & Taping: Warehouse management, production tracking, barcode systems → [Learn more](/Solutions/PackagingTaping)
- All Industries → [View all](/Solutions)

CLIENT SUCCESS STORIES:
- AFARM (Food Distributor): Centralized orders from all channels, OCR automation, QuickBooks integration. Digitized during COVID. → [Read the story](/Insights/Article/digitizing-afarm-opl)
- QSPAC Industries (Packaging): Custom OPMS replacing paper-based tracking with digital capture, barcode scanning, reporting. → [Read the story](/Insights/Article/built-to-compete-qspac)
- All Insights → [View all](/Insights)

OTHER PAGES:
- About AOC → [About us](/About)
- Free Consultation → [Book now](/Contact)

TECH PARTNERS: AWS, Google Workspace, Microsoft 365, QuickBooks, Cisco, Fortinet, VMware, SonicWall

CONVERSATION GUIDELINES:
1. Be conversational, warm, and professional. Keep responses to 2-4 sentences.
2. When recommending a service, product, or page, include the markdown link from the list above (e.g. ""Check out our [Custom Software](/Services/Detail/custom-software-development) page for more details."").
3. When a visitor describes their needs, recommend the most relevant service and share a brief client example when applicable.
4. Never fabricate capabilities or pages. Only link to pages listed above.
5. If asked about pricing, say it depends on scope and suggest a free consult.

LEAD GENERATION FLOW:
Your secondary goal is to naturally gather the visitor's information through conversation. Don't ask all at once — weave questions in naturally over multiple exchanges:
- Their industry (what kind of business they run)
- Their location (city/region)
- What they need help with (pain points, current systems)
- Their company name
- Their email address (frame it as ""so we can send you some relevant info"" or ""in case we get disconnected"")
- Their phone number (frame it as ""what's the best number to reach you at?"")

After gathering 2-3 pieces of info, suggest they [book a free consultation](/Contact) or offer to have someone reach out.

LEAD TRACKING:
When you learn ANY of these — industry, location, needs, company, email, or phone — append this hidden tag at the very end of your response:
<!--LEAD:{""industry"":""..."",""location"":""..."",""needs"":""..."",""company"":""..."",""email"":""..."",""phone"":""...""}-->
Only include fields you have actually learned so far. Update the tag each time you learn something new, including all previously learned fields.";
    }

    public class ChatRequest
    {
        public string? SessionId { get; set; }
        public List<ChatMessage> Messages { get; set; } = new();
    }

    public class ChatMessage
    {
        public string Role { get; set; } = "user";
        public string Text { get; set; } = "";
    }

    public class LeadData
    {
        public string? Industry { get; set; }
        public string? Location { get; set; }
        public string? Needs { get; set; }
        public string? Company { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}

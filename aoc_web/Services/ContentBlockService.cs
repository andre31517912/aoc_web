using aoc_web.Data;
using aoc_web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace aoc_web.Services
{
    public class ContentBlockService
    {
        private readonly AocDbContext _db;
        private readonly IMemoryCache _cache;
        private const int CacheMinutes = 30;

        public ContentBlockService(AocDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Dictionary<string, string>> GetPageAsync(string pageKey)
        {
            var cacheKey = $"cb_page_{pageKey}";

            if (_cache.TryGetValue(cacheKey,
                out Dictionary<string, string>? cached))
                return cached ?? new();

            var blocks = await _db.ContentBlocks
                .Where(cb => cb.PageKey == pageKey)
                .ToListAsync();

            var dict = blocks.ToDictionary(
                cb => cb.BlockKey,
                cb => cb.Content);

            _cache.Set(cacheKey, dict,
                TimeSpan.FromMinutes(CacheMinutes));

            return dict;
        }

        public async Task SaveAsync(
            string pageKey,
            string blockKey,
            string content)
        {
            var block = await _db.ContentBlocks
                .FirstOrDefaultAsync(cb =>
                    cb.PageKey == pageKey &&
                    cb.BlockKey == blockKey);

            if (block == null)
            {
                block = new ContentBlock
                {
                    PageKey = pageKey,
                    BlockKey = blockKey,
                    Content = content
                };
                _db.ContentBlocks.Add(block);
            }
            else
            {
                block.Content = content;
                block.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            _cache.Remove($"cb_page_{pageKey}");
        }
    }
}
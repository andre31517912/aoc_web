using aoc_web.Models;
using Microsoft.EntityFrameworkCore;
using Devart.Data.MySql.Entity.Configuration;

namespace aoc_web.Data
{
    public class AocDbContext : DbContext
    {
        public AocDbContext(DbContextOptions<AocDbContext> options) : base(options) { }

        public DbSet<ContentBlock> ContentBlocks { get; set; }
        public DbSet<ContactSubmission> ContactSubmissions { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Solution> Solutions { get; set; }
        public DbSet<TechPartner> TechPartners { get; set; }
        public DbSet<NewsArticle> NewsArticles { get; set; }
        public DbSet<ChatLead> ChatLeads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ContentBlock>(e =>
            {
                e.HasIndex(cb => new { cb.PageKey, cb.BlockKey }).IsUnique();
            });

            modelBuilder.Entity<Solution>(e =>
            {
                e.Property(s => s.FeaturesJson).HasColumnName("Features");
                e.Ignore(s => s.Features);
            });
        }
    }
}
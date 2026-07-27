using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace aoc_web.Models
{
    [Table("Services")]
    public class Service
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Slug { get; set; } = string.Empty;
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string Excerpt { get; set; } = string.Empty;
        [Required] public string Body { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string Category { get; set; } = string.Empty;
        public short SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    [Table("Solutions")]
    public class Solution
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Slug { get; set; } = string.Empty;
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [Required, MaxLength(80)]  public string Badge { get; set; } = string.Empty;
        [Required, MaxLength(500)] public string Excerpt { get; set; } = string.Empty;
        [Required] public string Body { get; set; } = string.Empty;
        public string? FeaturesJson { get; set; }

        [NotMapped]
        public List<string> Features
        {
            get => string.IsNullOrEmpty(FeaturesJson)
                ? new List<string>()
                : System.Text.Json.JsonSerializer.Deserialize<List<string>>(FeaturesJson) ?? new();
            set => FeaturesJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public short SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    [Table("TeamMembers")]
    public class TeamMember
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(150)] public string FullName { get; set; } = string.Empty;
        [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
        public string? Bio { get; set; }
        [Required, MaxLength(3)]   public string Initials { get; set; } = string.Empty;
        [MaxLength(20)]            public string AvatarColor { get; set; } = "#1D4ED8";
        public bool IsActive { get; set; } = true;
        public short SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    [Table("Testimonials")]
    public class Testimonial
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string ClientName { get; set; } = string.Empty;
        [MaxLength(200)] public string? Company { get; set; }
        [MaxLength(100)] public string? Industry { get; set; }
        [Required] public string Quote { get; set; } = string.Empty;
        [Range(1, 5)] public byte Rating { get; set; } = 5;
        public bool IsApproved { get; set; } = false;
        public bool IsFeatured { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }

    [Table("NewsArticles")]
    public class NewsArticle
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(150)] public string Slug { get; set; } = string.Empty;
        [Required, MaxLength(300)] public string Title { get; set; } = string.Empty;
        [Required, MaxLength(600)] public string Summary { get; set; } = string.Empty;
        [Required] public string Body { get; set; } = string.Empty;
        [MaxLength(150)] public string? Author { get; set; }
        [MaxLength(50)] public string? Category { get; set; }
        public DateTime? PublishedAt { get; set; }
        [NotMapped] public string? ImageUrl { get; set; }
        public bool IsPublished { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    [Table("TechPartners")]
    public class TechPartner
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        [MaxLength(300)] public string? WebsiteUrl { get; set; }
        [MaxLength(300)] public string? LogoSvgPath { get; set; }
        public short SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    [Table("ContactSubmissions")]
    public class ContactSubmission
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(254)] public string Email { get; set; } = string.Empty;
        [Phone, MaxLength(30)] public string? Phone { get; set; }
        [MaxLength(200)] public string? Company { get; set; }
        [MaxLength(300)] public string? Subject { get; set; }
        [Required] public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public bool IsArchived { get; set; } = false;
        [MaxLength(45)] public string? IpAddress { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    [Table("ChatLeads")]
    public class ChatLead
    {
        [Key] public int Id { get; set; }
        [MaxLength(100)] public string SessionId { get; set; } = string.Empty;
        [MaxLength(200)] public string? Industry { get; set; }
        [MaxLength(200)] public string? Location { get; set; }
        [MaxLength(500)] public string? Needs { get; set; }
        [MaxLength(200)] public string? CompanyName { get; set; }
        [MaxLength(254)] public string? Email { get; set; }
        [MaxLength(30)] public string? Phone { get; set; }
        [MaxLength(45)] public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    [Table("ContentBlocks")]
    public class ContentBlock
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string PageKey { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string BlockKey { get; set; } = string.Empty;
        [Required] public string Content { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
    }
}

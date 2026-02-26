namespace KF_PortfolioApi.Models
{
    public class Project
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string? LongDescription { get; set; }

        public string TechStack { get; set; } = string.Empty;

        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }
        public bool IsPublished { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}

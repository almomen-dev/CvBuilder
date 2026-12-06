namespace CvBuilder.Domain.Entities
{
    // Step 1: Represents a user's CV document.
    public class Cv
    {
        public int Id { get; set; }

        // Foreign key to ApplicationUser
        public string UserId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        // Foreign key to Template
        public int TemplateId { get; set; } = 1;

        // Visual styling options for the CV preview and PDF
        public string AccentColor { get; set; } = "#0d6efd";

        public string FontFamily { get; set; } = "Inter, Arial, sans-serif";

        // Public sharing settings
        public bool IsPublic { get; set; } = false;

        public string? PublicSlug { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Template? Template { get; set; }
        public ICollection<CvSection> Sections { get; set; } = new List<CvSection>();
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}

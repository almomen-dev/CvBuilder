namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO used to pass CV data between the Application layer and Views.
    // We NEVER pass Domain Entities directly to Views.
    public class CvDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int TemplateId { get; set; } = 1;
        public string TemplateName { get; set; } = "Modern";
        public string AccentColor { get; set; } = "#0d6efd";
        public string FontFamily { get; set; } = "Inter, Arial, sans-serif";
        public bool IsPublic { get; set; }
        public string? PublicSlug { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<CvSectionDto> Sections { get; set; } = new List<CvSectionDto>();
    }
}

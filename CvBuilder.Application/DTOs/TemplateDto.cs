namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO representing a CV template.
    public class TemplateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public bool IsPremium { get; set; }
    }
}

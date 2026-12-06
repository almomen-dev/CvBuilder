namespace CvBuilder.Domain.Entities
{
    // Step 1: Represents a CV design template (Free or Premium).
    public class Template
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ThumbnailUrl { get; set; } = string.Empty;

        // True if only Premium users can select this template
        public bool IsPremium { get; set; }

        // Navigation property: CVs using this template
        public ICollection<Cv> Cvs { get; set; } = new List<Cv>();
    }
}

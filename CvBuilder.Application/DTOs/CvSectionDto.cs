using CvBuilder.Domain.Enums;

namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO representing a single CV section for display and editing.
    public class CvSectionDto
    {
        public int Id { get; set; }
        public int CvId { get; set; }
        public SectionType SectionType { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; } = true;
        public string Content { get; set; } = "{}";
    }
}

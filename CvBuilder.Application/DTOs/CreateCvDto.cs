using System.ComponentModel.DataAnnotations;

namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO used when the user submits the Create CV form.
    public class CreateCvDto
    {
        [Required(ErrorMessage = "Please enter a title for your CV.")]
        [StringLength(120, ErrorMessage = "Title cannot exceed 120 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int TemplateId { get; set; } = 1;

        public string AccentColor { get; set; } = "#0d6efd";

        public string FontFamily { get; set; } = "Inter, Arial, sans-serif";
    }
}

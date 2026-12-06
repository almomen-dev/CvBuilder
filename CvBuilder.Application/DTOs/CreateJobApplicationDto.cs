using System.ComponentModel.DataAnnotations;
using CvBuilder.Domain.Enums;

namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO used when adding a new job application.
    public class CreateJobApplicationDto
    {
        [Required(ErrorMessage = "Please select a CV.")]
        public int CvId { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(120)]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role title is required.")]
        [StringLength(120)]
        public string Role { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime AppliedDate { get; set; } = DateTime.Today;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
    }
}

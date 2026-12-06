using CvBuilder.Domain.Enums;

namespace CvBuilder.Application.DTOs
{
    // Step 2: DTO representing a tracked job application.
    public class JobApplicationDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int CvId { get; set; }
        public string CvTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime AppliedDate { get; set; }
        public ApplicationStatus Status { get; set; }
    }
}

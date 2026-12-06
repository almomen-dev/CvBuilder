using CvBuilder.Domain.Enums;

namespace CvBuilder.Domain.Entities
{
    // Step 1: Tracks a job application linked to a specific CV.
    public class JobApplication
    {
        public int Id { get; set; }

        // Foreign key to ApplicationUser
        public string UserId { get; set; } = string.Empty;

        // Foreign key to the CV used for this application
        public int CvId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

        // Navigation properties
        public Cv? Cv { get; set; }
    }
}

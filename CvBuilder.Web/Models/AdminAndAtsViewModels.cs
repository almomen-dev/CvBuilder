using CvBuilder.Application.DTOs;

namespace CvBuilder.Web.Models
{
    // ViewModels for Admin Dashboard and Management pages (never exposing Domain entities)
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int PremiumUsers { get; set; }
        public int FreeUsers { get; set; }
        public int TotalTemplates { get; set; }
    }

    public class AdminUserItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPremium { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsSuspended { get; set; }
        public bool IsCurrentUser { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AtsCheckViewModel
    {
        public int SelectedCvId { get; set; }
        public string JobDescription { get; set; } = string.Empty;
        public List<CvDto> AvailableCvs { get; set; } = new();
        public AtsResultDto? Result { get; set; }
    }
}

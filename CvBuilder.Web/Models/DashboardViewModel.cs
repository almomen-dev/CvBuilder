using CvBuilder.Application.DTOs;

namespace CvBuilder.Web.Models;

public sealed class DashboardViewModel
{
    public string FullName { get; set; } = "there";
    public bool IsPremium { get; set; }
    public int ApplicationCount { get; set; }
    public int InterviewCount { get; set; }
    public int OfferCount { get; set; }
    public AdminDashboardViewModel? AdminOverview { get; set; }
    public List<CvDto> Cvs { get; set; } = [];
    public List<JobApplicationDto> RecentApplications { get; set; } = [];
}

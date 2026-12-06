using CvBuilder.Application.DTOs;
using CvBuilder.Domain.Enums;

namespace CvBuilder.Application.Interfaces
{
    // Step 2: Application service interface for tracking job applications.
    public interface IJobApplicationService
    {
        Task<List<JobApplicationDto>> GetAllByUserAsync(string userId);
        Task<JobApplicationDto> CreateAsync(string userId, CreateJobApplicationDto dto);
        Task UpdateStatusAsync(int id, string userId, ApplicationStatus status);
        Task DeleteAsync(int id, string userId);
    }
}

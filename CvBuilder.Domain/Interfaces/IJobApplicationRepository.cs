using CvBuilder.Domain.Entities;

namespace CvBuilder.Domain.Interfaces
{
    // Step 1: Repository contract for accessing job applications.
    public interface IJobApplicationRepository
    {
        Task<List<JobApplication>> GetAllByUserIdAsync(string userId);
        Task<JobApplication?> GetByIdAsync(int id);
        Task<JobApplication> AddAsync(JobApplication jobApplication);
        Task UpdateAsync(JobApplication jobApplication);
        Task DeleteAsync(int id);
    }
}

using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Interfaces;
using CvBuilder.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvBuilder.Infrastructure.Repositories
{
    // Step 3: EF Core repository for JobApplication CRUD operations.
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly CvBuilderDbContext _context;

        public JobApplicationRepository(CvBuilderDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobApplication>> GetAllByUserIdAsync(string userId)
        {
            return await _context.JobApplications
                .Include(j => j.Cv)
                .Where(j => j.UserId == userId)
                .OrderByDescending(j => j.AppliedDate)
                .ToListAsync();
        }

        public async Task<JobApplication?> GetByIdAsync(int id)
        {
            return await _context.JobApplications
                .Include(j => j.Cv)
                .FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<JobApplication> AddAsync(JobApplication jobApplication)
        {
            await _context.JobApplications.AddAsync(jobApplication);
            await _context.SaveChangesAsync();
            return jobApplication;
        }

        public async Task UpdateAsync(JobApplication jobApplication)
        {
            _context.JobApplications.Update(jobApplication);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.JobApplications.FindAsync(id);
            if (entity != null)
            {
                _context.JobApplications.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}

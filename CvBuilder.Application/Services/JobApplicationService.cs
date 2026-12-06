using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Enums;
using CvBuilder.Domain.Interfaces;

namespace CvBuilder.Application.Services
{
    // Step 2: Manages job application tracking with manual DTO mapping.
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly ICvRepository _cvRepository;

        public JobApplicationService(
            IJobApplicationRepository jobApplicationRepository,
            ICvRepository cvRepository)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _cvRepository = cvRepository;
        }

        public async Task<List<JobApplicationDto>> GetAllByUserAsync(string userId)
        {
            // Step 1: Fetch job applications owned by the user
            var applications = await _jobApplicationRepository.GetAllByUserIdAsync(userId);

            // Step 2: Manually map entities to DTOs
            var result = new List<JobApplicationDto>();
            foreach (var app in applications)
            {
                result.Add(new JobApplicationDto
                {
                    Id = app.Id,
                    UserId = app.UserId,
                    CvId = app.CvId,
                    CvTitle = app.Cv?.Title ?? "CV",
                    CompanyName = app.CompanyName,
                    Role = app.Role,
                    AppliedDate = app.AppliedDate,
                    Status = app.Status
                });
            }

            return result;
        }

        public async Task<JobApplicationDto> CreateAsync(string userId, CreateJobApplicationDto dto)
        {
            // Step 1: Verify the chosen CV belongs to this user
            var cv = await _cvRepository.GetByIdAsync(dto.CvId);
            if (cv == null || cv.UserId != userId)
            {
                throw new InvalidOperationException("Please select one of your own CVs.");
            }

            // Step 2: Create entity
            var entity = new JobApplication
            {
                UserId = userId,
                CvId = dto.CvId,
                CompanyName = dto.CompanyName.Trim(),
                Role = dto.Role.Trim(),
                AppliedDate = dto.AppliedDate == default ? DateTime.Today : dto.AppliedDate,
                Status = dto.Status
            };

            // Step 3: Save to database
            var saved = await _jobApplicationRepository.AddAsync(entity);

            // Step 4: Return DTO
            return new JobApplicationDto
            {
                Id = saved.Id,
                UserId = saved.UserId,
                CvId = saved.CvId,
                CvTitle = cv.Title,
                CompanyName = saved.CompanyName,
                Role = saved.Role,
                AppliedDate = saved.AppliedDate,
                Status = saved.Status
            };
        }

        public async Task UpdateStatusAsync(int id, string userId, ApplicationStatus status)
        {
            // Step 1: Load existing job application and verify ownership
            var existing = await _jobApplicationRepository.GetByIdAsync(id);
            if (existing == null || existing.UserId != userId)
            {
                throw new KeyNotFoundException("Job application not found.");
            }

            // Step 2: Update status and save
            existing.Status = status;
            await _jobApplicationRepository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id, string userId)
        {
            // Step 1: Load existing job application and verify ownership
            var existing = await _jobApplicationRepository.GetByIdAsync(id);
            if (existing == null || existing.UserId != userId)
            {
                throw new KeyNotFoundException("Job application not found.");
            }

            // Step 2: Delete from database
            await _jobApplicationRepository.DeleteAsync(id);
        }
    }
}

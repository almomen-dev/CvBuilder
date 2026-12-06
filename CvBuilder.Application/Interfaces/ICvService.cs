using CvBuilder.Application.DTOs;

namespace CvBuilder.Application.Interfaces
{
    // Step 2: Application service interface for managing CVs and enforcing SaaS rules.
    public interface ICvService
    {
        Task<List<CvDto>> GetAllByUserAsync(string userId);
        Task<CvDto?> GetByIdAsync(int id, string userId);
        Task<CvDto> CreateAsync(string userId, CreateCvDto dto);
        Task UpdateAsync(string userId, CvDto dto);
        Task UpdateSectionAsync(string userId, UpdateCvSectionDto dto);
        Task DeleteAsync(int id, string userId);
        Task<CvDto> DuplicateAsync(int id, string userId);
        Task<CvDto?> GetPublicCvAsync(string slug);
    }
}

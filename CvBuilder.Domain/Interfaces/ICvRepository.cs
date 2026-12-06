using CvBuilder.Domain.Entities;

namespace CvBuilder.Domain.Interfaces
{
    // Step 1: Repository contract for accessing CV data in the database.
    public interface ICvRepository
    {
        Task<List<Cv>> GetAllByUserIdAsync(string userId);
        Task<Cv?> GetByIdAsync(int id);
        Task<Cv> AddAsync(Cv cv);
        Task UpdateAsync(Cv cv);
        Task DeleteAsync(int id);
        Task<Cv?> GetByPublicSlugAsync(string slug);
    }
}

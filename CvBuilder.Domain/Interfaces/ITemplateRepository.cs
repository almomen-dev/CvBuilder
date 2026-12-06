using CvBuilder.Domain.Entities;

namespace CvBuilder.Domain.Interfaces
{
    // Step 1: Repository contract for accessing CV templates.
    public interface ITemplateRepository
    {
        Task<List<Template>> GetAllAsync();
        Task<Template?> GetByIdAsync(int id);
    }
}

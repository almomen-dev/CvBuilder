using CvBuilder.Application.DTOs;

namespace CvBuilder.Application.Interfaces
{
    // Step 2: Application service interface for reading CV templates.
    public interface ITemplateService
    {
        Task<List<TemplateDto>> GetAllAsync();
        Task<TemplateDto?> GetByIdAsync(int id);
    }
}

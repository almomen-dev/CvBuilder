using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Interfaces;

namespace CvBuilder.Application.Services
{
    // Step 2: Reads CV templates and maps them manually to TemplateDto.
    public class TemplateService : ITemplateService
    {
        private readonly ITemplateRepository _templateRepository;

        public TemplateService(ITemplateRepository templateRepository)
        {
            _templateRepository = templateRepository;
        }

        public async Task<List<TemplateDto>> GetAllAsync()
        {
            // Step 1: Fetch all templates from repository
            var templates = await _templateRepository.GetAllAsync();

            // Step 2: Manually map each Template entity to TemplateDto
            var result = new List<TemplateDto>();
            foreach (var template in templates)
            {
                result.Add(new TemplateDto
                {
                    Id = template.Id,
                    Name = template.Name,
                    Description = template.Description,
                    ThumbnailUrl = template.ThumbnailUrl,
                    IsPremium = template.IsPremium
                });
            }

            return result;
        }

        public async Task<TemplateDto?> GetByIdAsync(int id)
        {
            // Step 1: Fetch single template by ID
            var template = await _templateRepository.GetByIdAsync(id);
            if (template == null)
            {
                return null;
            }

            // Step 2: Map to DTO
            return new TemplateDto
            {
                Id = template.Id,
                Name = template.Name,
                Description = template.Description,
                ThumbnailUrl = template.ThumbnailUrl,
                IsPremium = template.IsPremium
            };
        }
    }
}

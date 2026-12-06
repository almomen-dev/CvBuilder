using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Interfaces;
using CvBuilder.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvBuilder.Infrastructure.Repositories
{
    // Step 3: EF Core repository for reading CV templates.
    public class TemplateRepository : ITemplateRepository
    {
        private readonly CvBuilderDbContext _context;

        public TemplateRepository(CvBuilderDbContext context)
        {
            _context = context;
        }

        public async Task<List<Template>> GetAllAsync()
        {
            return await _context.Templates
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<Template?> GetByIdAsync(int id)
        {
            return await _context.Templates
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}

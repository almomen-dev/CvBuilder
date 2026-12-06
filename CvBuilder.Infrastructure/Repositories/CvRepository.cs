using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Interfaces;
using CvBuilder.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvBuilder.Infrastructure.Repositories
{
    // Step 3: EF Core repository for CV CRUD operations.
    public class CvRepository : ICvRepository
    {
        private readonly CvBuilderDbContext _context;

        public CvRepository(CvBuilderDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cv>> GetAllByUserIdAsync(string userId)
        {
            return await _context.Cvs
                .Include(c => c.Template)
                .Include(c => c.Sections)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync();
        }

        public async Task<Cv?> GetByIdAsync(int id)
        {
            return await _context.Cvs
                .Include(c => c.Template)
                .Include(c => c.Sections)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cv> AddAsync(Cv cv)
        {
            await _context.Cvs.AddAsync(cv);
            await _context.SaveChangesAsync();
            return cv;
        }

        public async Task UpdateAsync(Cv cv)
        {
            _context.Cvs.Update(cv);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cv = await _context.Cvs.FindAsync(id);
            if (cv != null)
            {
                _context.Cvs.Remove(cv);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Cv?> GetByPublicSlugAsync(string slug)
        {
            return await _context.Cvs
                .Include(c => c.Template)
                .Include(c => c.Sections)
                .FirstOrDefaultAsync(c => c.PublicSlug == slug);
        }
    }
}

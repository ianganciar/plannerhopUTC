using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories
{
    public class DayFocusRepository : IDayFocusRepository
    {
        private readonly AppDbContext _context;

        public DayFocusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DayFocus?> GetByIdAsync(Guid id, string userId)
        {
            return await _context.DayFocuses
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task<DayFocus?> GetByDateAsync(DateTime date, string userId)
        {
            return await _context.DayFocuses
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.ReferenceDate.Date == date.Date && e.UserId == userId);
        }

        public async Task<List<DayFocus>> GetAllByUserAsync(string userId)
        {
            return await _context.DayFocuses
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderBy(f => f.ReferenceDate)
                .ToListAsync();
        }

        public async Task AddAsync(DayFocus dayFocus)
        {
            await _context.DayFocuses.AddAsync(dayFocus);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DayFocus updatedFocus)
        {
            var existingFocus = await _context.DayFocuses
                .FirstOrDefaultAsync(e => e.Id == updatedFocus.Id && e.UserId == updatedFocus.UserId);

            if (existingFocus != null)
            {
                _context.Entry(existingFocus).CurrentValues.SetValues(updatedFocus);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteAsync(Guid id, string userId)
        {
            var focus = await _context.DayFocuses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (focus == null) return false;

            _context.DayFocuses.Remove(focus);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories
{
    public class MonthFocusRepository : IMonthFocusRepository
    {
        private readonly AppDbContext _context;

        public MonthFocusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MonthFocus?> GetByIdAsync(Guid id, string userId)
        {
            return await _context.MonthFocuses
                .AsNoTracking()
                .Include(x => x.PlannerTasks)
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task<List<MonthFocus>> GetAllByUserAsync(string userId, DateTime ReferenceDate)
        {
            return await _context.MonthFocuses
                .AsNoTracking()
                .Include(x => x.PlannerTasks)
                .Where(f => f.UserId == userId && f.ReferenceDate.Month == ReferenceDate.Month)
                .OrderBy(f => f.ReferenceDate)
                .ToListAsync();
        }

        public async Task AddAsync(MonthFocus monthFocus)
        {
            await _context.MonthFocuses.AddAsync(monthFocus);
        }

        public async Task UpdateAsync(MonthFocus updatedFocus)
        {
            var existingFocus = await _context.MonthFocuses
                .FirstOrDefaultAsync(e => e.Id == updatedFocus.Id && e.UserId == updatedFocus.UserId);

            if (existingFocus != null)
            {
                _context.Entry(existingFocus).CurrentValues.SetValues(updatedFocus);
            }
        }

        public async Task<bool> DeleteAsync(Guid id, string userId)
        {
            var focus = await _context.MonthFocuses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (focus == null) return false;

            _context.MonthFocuses.Remove(focus);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

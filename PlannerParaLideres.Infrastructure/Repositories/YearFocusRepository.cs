using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class YearFocusRepository : IYearFocusRepository
{
    private readonly AppDbContext _context;

    public YearFocusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<YearFocus?> GetByIdAsync(Guid id, string userId)
    {
        return await _context.YearFocuses
            .AsNoTracking()
            .Include(x => x.PlannerTasks)
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
    }

    public async Task<List<YearFocus>> GetAllByUserAsync(string userId, int referenceYear)
    {
        return await _context.YearFocuses
            .AsNoTracking()
            .Include(x => x.PlannerTasks)
            .Where(f => f.UserId == userId && f.ReferenceYear == referenceYear)
            .OrderBy(f => f.ReferenceYear)
            .ToListAsync();
    }

    public async Task AddAsync(YearFocus yearFocus)
    {
        await _context.YearFocuses.AddAsync(yearFocus);
    }

    public async Task UpdateAsync(YearFocus updatedFocus)
    {
        var existingFocus = await _context.YearFocuses
            .FirstOrDefaultAsync(e => e.Id == updatedFocus.Id && e.UserId == updatedFocus.UserId);

        if (existingFocus != null)
        {
            _context.Entry(existingFocus).CurrentValues.SetValues(updatedFocus);
        }
    }

    public async Task<bool> DeleteAsync(Guid id, string userId)
    {
        var focus = await _context.YearFocuses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (focus == null) return false;

        _context.YearFocuses.Remove(focus);
        await _context.SaveChangesAsync();
        return true;
    }
}

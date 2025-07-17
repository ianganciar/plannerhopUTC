using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class LeaderMonthlyChecklistItemRepository : ILeaderMonthlyChecklistItemRepository
{
    private readonly AppDbContext _context;

    public LeaderMonthlyChecklistItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaderMonthlyChecklistItem>> GetUserChecklistForMonthAsync(string userId, DateTime checklistMonth)
    {
        return await _context.LeaderMonthlyChecklistItems
    .Include(x => x.PlannerTasks) // <- Adicionado
    .Where(c => c.UserId == userId && c.ChecklistDate.Month == checklistMonth.Month && c.ChecklistDate.Year == checklistMonth.Year)
    .ToListAsync();

    }

    public async Task<LeaderMonthlyChecklistItem?> GetChecklistItemByIdAsync(Guid id)
    {
        return await _context.LeaderMonthlyChecklistItems
            .Include(x => x.PlannerTasks)
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task AddChecklistItemAsync(LeaderMonthlyChecklistItem checklistItem)
    {
        _context.LeaderMonthlyChecklistItems.Add(checklistItem);
        await _context.SaveChangesAsync();
    }
    public async Task AddRangeAsync(IEnumerable<LeaderMonthlyChecklistItem> items)
    {
        await _context.LeaderMonthlyChecklistItems.AddRangeAsync(items);
    }

    public async Task UpdateChecklistItemAsync(LeaderMonthlyChecklistItem checklistItem)
    {
        _context.LeaderMonthlyChecklistItems.Update(checklistItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteChecklistItemAsync(Guid id)
    {
        var checklistItem = await GetChecklistItemByIdAsync(id);
        if (checklistItem != null)
        {
            _context.LeaderMonthlyChecklistItems.Remove(checklistItem);
            await _context.SaveChangesAsync();
        }
    }
}
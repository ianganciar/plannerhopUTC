using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Repositories;
public interface ILeaderMonthlyChecklistItemRepository
{
    Task<List<LeaderMonthlyChecklistItem>> GetUserChecklistForMonthAsync(string userId, DateTime checklistMonth);
    Task<LeaderMonthlyChecklistItem?> GetChecklistItemByIdAsync(Guid id);
    Task AddChecklistItemAsync(LeaderMonthlyChecklistItem checklistItem);
    Task UpdateChecklistItemAsync(LeaderMonthlyChecklistItem checklistItem);
    Task DeleteChecklistItemAsync(Guid id);
    Task AddRangeAsync(IEnumerable<LeaderMonthlyChecklistItem> items);
}

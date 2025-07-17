using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Domain.Repositories;
public interface IMonthFocusRepository
{
    Task<MonthFocus?> GetByIdAsync(Guid id, string userId);
    Task<List<MonthFocus>> GetAllByUserAsync(string userId, DateTime ReferenceDate);
    Task AddAsync(MonthFocus monthFocus);
    Task UpdateAsync(MonthFocus updatedFocus);
    Task<bool> DeleteAsync(Guid id, string userId);
}
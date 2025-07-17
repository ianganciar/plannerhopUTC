using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Domain.Repositories;
public interface IDayFocusRepository
{
    Task<DayFocus?> GetByIdAsync(Guid id, string userId);
    Task<DayFocus?> GetByDateAsync(DateTime date, string userId);
    Task<List<DayFocus>> GetAllByUserAsync(string userId);
    Task AddAsync(DayFocus dayFocus);
    Task UpdateAsync(DayFocus updatedFocus);
    Task<bool> DeleteAsync(Guid id, string userId);
}

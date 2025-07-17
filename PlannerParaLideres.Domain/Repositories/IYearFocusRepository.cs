using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Domain.Repositories;
public interface IYearFocusRepository
{
    Task<YearFocus?> GetByIdAsync(Guid id, string userId);
    Task<List<YearFocus>> GetAllByUserAsync(string userId, int referenceYear);
    Task AddAsync(YearFocus yearFocus);
    Task UpdateAsync(YearFocus updatedFocus);
    Task<bool> DeleteAsync(Guid id, string userId);
}

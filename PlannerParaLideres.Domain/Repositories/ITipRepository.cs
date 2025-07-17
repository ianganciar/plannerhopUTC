using PlannerParaLideres.Domain.Entities.Tips;

namespace PlannerParaLideres.Domain.Repositories;
public interface ITipRepository
{
    Task<Tip?> GetByIdAsync(Guid id);
    Task<List<Tip>> GetAllAsync(DateTime startDate, DateTime endDate, TipTypeEnum tipType);
    Task AddAsync(Tip newTip);
    Task UpdateAsync(Tip updatedTip);
    Task<bool> DeleteAsync(Guid id);
    Task AddBulkAsync(List<Tip> tips);
    Task<Tip?> GetByTitleAndReferenceDateAsync(string title, DateTime referenceDate);
}

using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Repositories;
public interface IPlannerTaskRepository
{
    Task<PlannerTask?> GetByIdAsync(Guid id, string userId);
    Task<PlannerTask?> GetByIdIgnoringFiltersAsync(Guid id, string userId);
    Task<List<PlannerTask>> GetAllAsync(string userId, DateTime startDate, DateTime endDate, TaskTypeEnum? taskType = null);
    Task AddAsync(PlannerTask newTask);
    Task UpdateAsync(PlannerTask updatedTask);
    Task RestoreAsync(PlannerTask updatedTask);
    Task<int> GetTotalPendingTasksCountAsync(string userId, TaskTypeEnum? taskType = null);
    Task<List<PlannerTask>> GetPendingTasksAsync(string userId, int page, int pageSize, TaskTypeEnum? taskType = null);
    Task<PlannerTask?> GetByGoogleEventIdAsync(string googleEventId, string userId);
    Task<PlannerTask?> GetByMicrosoftEventIdAsync(string eventId, string userId);
}

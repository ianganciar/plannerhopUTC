using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.PlannerTaskServices;

public interface IPlannerTaskApiService
{
    Task<Result<List<PlannerTaskViewModel>>> GetPlannerTasksAsync(DateTime? startDate, DateTime? endDate, TaskTypeEnum? taskType = null);
    Task<Result<PlannerTaskViewModel>> CreatePlannerTaskAsync(PlannerTaskInputModel model);
    Task<Result> UpdatePlannerTaskAsync(Guid id, PlannerTaskInputModel model);
    Task<Result<List<TaskListViewModel>>> GetTaskListAsync();
    Task<Result> DeletePlannerTaskAsync(Guid id);
    Task<Result<PaginatedPendingTasksViewModel>> GetPendingTasksAsync(int page, int pageSize, TaskTypeEnum? taskType = null);
    Task<Result> RestorePlannerTaskAsync(Guid id);
}

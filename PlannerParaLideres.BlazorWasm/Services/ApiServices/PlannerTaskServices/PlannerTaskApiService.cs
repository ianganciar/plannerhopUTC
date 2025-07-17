using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.PlannerTaskServices;

public class PlannerTaskApiService : IPlannerTaskApiService
{
    private readonly IBaseApiService _baseApiService;

    public PlannerTaskApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<PlannerTaskViewModel>> CreatePlannerTaskAsync(PlannerTaskInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<PlannerTaskInputModel, PlannerTaskViewModel>("plannertask", model);
    }

    public async Task<Result<List<PlannerTaskViewModel>>> GetPlannerTasksAsync(DateTime? startDate, DateTime? endDate, TaskTypeEnum? taskType = null)
    {
        var url = $"plannertask?startDate={startDate:O}&endDate={endDate:O}";

        if (taskType.HasValue)
        {
            url += $"&taskType={taskType.Value}";
        }

        return await _baseApiService.GetAsync<List<PlannerTaskViewModel>>(url);
    }

    public Task<Result> UpdatePlannerTaskAsync(Guid id, PlannerTaskInputModel model)
    {
        return _baseApiService.PutAsync($"plannertask/{id}", model);
    }

    public async Task<Result<List<TaskListViewModel>>> GetTaskListAsync()
    {
        return await _baseApiService.GetAsync<List<TaskListViewModel>>("tasklist");
    }

    public Task<Result> DeletePlannerTaskAsync(Guid id)
    {
        return _baseApiService.DeleteAsync($"plannertask/{id}");
    }

    public async Task<Result<PaginatedPendingTasksViewModel>> GetPendingTasksAsync(int page, int pageSize, TaskTypeEnum? taskType = null)
    {
        var url = $"plannertask/pending?page={page}&pageSize={pageSize}";

        if (taskType.HasValue)
        {
            url += $"&taskType={taskType.Value}";
        }

        return await _baseApiService.GetAsync<PaginatedPendingTasksViewModel>(url);
    }

    public async Task<Result> RestorePlannerTaskAsync(Guid id)
    {
        return await _baseApiService.PutAsync<object?>($"plannertask/restore/{id}",null);
    }
}

using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.PlannerTaskServices;

public interface IPlannerTaskService
{
    Task<Result<PlannerTaskViewModel>> GetByIdAsync(Guid id, string email, string timeZone = "America/Sao_Paulo");
    Task<Result<List<PlannerTaskViewModel>>> GetAllAsync(string email, DateTime startDate, DateTime endDate, TaskTypeEnum? taskType = null, string timeZone = "America/Sao_Paulo");
    Task<Result<PlannerTaskViewModel>> CreateAsync(PlannerTaskInputModel model, string email);
    Task<Result> UpdateAsync(Guid Id, PlannerTaskInputModel model, string email);
    Task<Result> DeleteAsync(Guid id, string email);
    Task<Result<PaginatedPendingTasksViewModel>> GetPendingTasksPaginatedAsync(string email, int page, int pageSize, TaskTypeEnum? taskType = null, string timeZone = "America/Sao_Paulo");
    Task<Result> RestoreAsync(Guid id, string email);
}
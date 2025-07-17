using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.LeaderMonthlyChecklist;

public interface ILeaderMonthlyChecklistApiService
{
    Task<Result<List<LeaderMonthlyChecklistItemViewModel>>> GetOrCreateChecklistForUserAsync(DateTime checklistMonth);
    Task<Result> AddChecklistItemAsync(AddChecklistItemInputModel model);
    Task<Result> ToggleChecklistCompletionAsync(Guid id);
    Task<Result> DeleteChecklistItemAsync(Guid id);
    Task<Result> UpdateChecklistItemAsync(Guid id, UpdateChecklistItemInputModel model);
    Task<Result<LeaderMonthlyChecklistItemViewModel>> GetChecklistItemByIdAsync(Guid id);

}
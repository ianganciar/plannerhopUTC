using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.LeaderMonthCheckList;
public interface ILeaderMonthlyChecklistService
{
    Task<Result<List<LeaderMonthlyChecklistItemViewModel>>> GetUserChecklistForMonthAsync(string email, DateTime month);
    Task<Result> ToggleChecklistItemCompletionAsync(Guid itemId, string email);
    Task<Result> AddUserChecklistItemAsync(AddChecklistItemInputModel model, string email);
    Task<Result> DeleteUserChecklistItemAsync(Guid itemId, string email);
    Task<Result> UpdateChecklistItemAsync(Guid itemId, UpdateChecklistItemInputModel model, string email);
    Task<Result<LeaderMonthlyChecklistItemViewModel>> GetChecklistItemByIdAsync(Guid id, string email);

}

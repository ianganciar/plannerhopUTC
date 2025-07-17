using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.LeaderMonthlyChecklist;

public class LeaderMonthlyChecklistApiService : ILeaderMonthlyChecklistApiService
{
    private readonly IBaseApiService _baseApiService;

    public LeaderMonthlyChecklistApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<List<LeaderMonthlyChecklistItemViewModel>>> GetOrCreateChecklistForUserAsync(DateTime checklistMonth)
    {
        return await _baseApiService.GetAsync<List<LeaderMonthlyChecklistItemViewModel>>(
            $"leadermonthlychecklist?month={checklistMonth:O}");
    }

    public async Task<Result<LeaderMonthlyChecklistItemViewModel>> GetChecklistItemByIdAsync(Guid id)
    {
        return await _baseApiService.GetAsync<LeaderMonthlyChecklistItemViewModel>($"leadermonthlychecklist/{id}");
    }


    public async Task<Result> AddChecklistItemAsync(AddChecklistItemInputModel model)
    {
        return await _baseApiService.PostAsync("leadermonthlychecklist", model);
    }

    public async Task<Result> ToggleChecklistCompletionAsync(Guid id)
    {
        return await _baseApiService.PutAsync<object?>($"leadermonthlychecklist/toggle-completion/{id}", null);
    }

    public async Task<Result> DeleteChecklistItemAsync(Guid id)
    {
        return await _baseApiService.DeleteAsync($"leadermonthlychecklist/{id}");
    }

    public async Task<Result> UpdateChecklistItemAsync(Guid id, UpdateChecklistItemInputModel model)
    {
        return await _baseApiService.PutAsync($"leadermonthlychecklist/{id}", model);
    }

}
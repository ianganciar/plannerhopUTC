using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.MonthFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.MonthFocusServices;

public class MonthFocusApiService : IMonthFocusApiService
{
    private readonly IBaseApiService _baseApiService;

    public MonthFocusApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<MonthFocusViewModel>> CreateMonthFocusAsync(MonthFocusInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<MonthFocusInputModel, MonthFocusViewModel>("monthfocus", model);
    }

    public async Task<Result<List<MonthFocusViewModel>>> GetMonthFocusesAsync(DateTime referenceDate)
    {
        var url = $"monthfocus?referenceDate={referenceDate:O}";
        return await _baseApiService.GetAsync<List<MonthFocusViewModel>>(url);
    }

    public Task<Result> UpdateMonthFocusAsync(Guid id, MonthFocusInputModel model)
    {
        return _baseApiService.PutAsync($"monthfocus/{id}", model);
    }

    public Task<Result> DeleteMonthFocusAsync(Guid id)
    {
        return _baseApiService.DeleteAsync($"monthfocus/{id}");
    }

    public async Task<Result<MonthFocusViewModel>> GetMonthFocusByIdAsync(Guid id)
    {
        return await _baseApiService.GetAsync<MonthFocusViewModel>($"monthfocus/{id}");
    }
}

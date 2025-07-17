using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.DayFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.DayFocusServices;

public class DayFocusApiService : IDayFocusApiService
{
    private readonly IBaseApiService _baseApiService;

    public DayFocusApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<DayFocusViewModel>> GetDayFocusByIdAsync(Guid id)
    {
        return await _baseApiService.GetAsync<DayFocusViewModel>($"dayfocus/{id}");
    }

    public async Task<Result<DayFocusViewModel>> GetDayFocusByDateAsync(DateTime referenceDate)
    {
        var url = $"dayfocus/by-date?referenceDate={referenceDate:O}";
        return await _baseApiService.GetAsync<DayFocusViewModel>(url);
    }

    public async Task<Result<DayFocusViewModel>> CreateOrUpdateDayFocusAsync(DayFocusInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<DayFocusInputModel, DayFocusViewModel>("dayfocus", model);
    }

    public async Task<Result> DeleteDayFocusAsync(Guid id)
    {
        return await _baseApiService.DeleteAsync($"dayfocus/{id}");
    }
}

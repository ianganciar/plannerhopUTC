using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.YearFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.YearFocusServices;

public class YearFocusApiService : IYearFocusApiService
{
    private readonly IBaseApiService _baseApiService;

    public YearFocusApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<YearFocusViewModel>> CreateYearFocusAsync(YearFocusInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<YearFocusInputModel, YearFocusViewModel>("yearfocus", model);
    }

    public async Task<Result<List<YearFocusViewModel>>> GetYearFocusesAsync(int referenceYear)
    {
        var url = $"yearfocus?referenceYear={referenceYear}";
        return await _baseApiService.GetAsync<List<YearFocusViewModel>>(url);
    }

    public Task<Result> UpdateYearFocusAsync(Guid id, YearFocusInputModel model)
    {
        return _baseApiService.PutAsync($"yearfocus/{id}", model);
    }

    public Task<Result> DeleteYearFocusAsync(Guid id)
    {
        return _baseApiService.DeleteAsync($"yearfocus/{id}");
    }

    public async Task<Result<YearFocusViewModel>> GetYearFocusByIdAsync(Guid id)
    {
        return await _baseApiService.GetAsync<YearFocusViewModel>($"yearfocus/{id}");
    }
}

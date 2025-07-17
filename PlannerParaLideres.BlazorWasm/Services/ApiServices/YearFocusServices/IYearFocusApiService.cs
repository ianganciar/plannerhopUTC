using PlannerParaLideres.Shared.DTOs.YearFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.YearFocusServices;

public interface IYearFocusApiService
{
    Task<Result<List<YearFocusViewModel>>> GetYearFocusesAsync(int referenceYear);
    Task<Result<YearFocusViewModel>> GetYearFocusByIdAsync(Guid id);
    Task<Result<YearFocusViewModel>> CreateYearFocusAsync(YearFocusInputModel model);
    Task<Result> UpdateYearFocusAsync(Guid id, YearFocusInputModel model);
    Task<Result> DeleteYearFocusAsync(Guid id);
}

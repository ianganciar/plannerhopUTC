using PlannerParaLideres.Shared.DTOs.MonthFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.MonthFocusServices;

public interface IMonthFocusApiService
{
    Task<Result<List<MonthFocusViewModel>>> GetMonthFocusesAsync(DateTime referenceDate);
    Task<Result<MonthFocusViewModel>> GetMonthFocusByIdAsync(Guid id);
    Task<Result<MonthFocusViewModel>> CreateMonthFocusAsync(MonthFocusInputModel model);
    Task<Result> UpdateMonthFocusAsync(Guid id, MonthFocusInputModel model);
    Task<Result> DeleteMonthFocusAsync(Guid id);
}

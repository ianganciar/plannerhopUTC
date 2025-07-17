using PlannerParaLideres.Shared.DTOs.DayFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.DayFocusServices;

public interface IDayFocusApiService
{
    Task<Result<DayFocusViewModel>> GetDayFocusByIdAsync(Guid id);
    Task<Result<DayFocusViewModel>> GetDayFocusByDateAsync(DateTime referenceDate);
    Task<Result<DayFocusViewModel>> CreateOrUpdateDayFocusAsync(DayFocusInputModel model);
    Task<Result> DeleteDayFocusAsync(Guid id);
}

using PlannerParaLideres.Shared.DTOs.DayFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.DayFocusServices;

public interface IDayFocusService
{
    Task<Result<DayFocusViewModel>> GetByIdAsync(Guid id, string email);
    Task<Result<DayFocusViewModel>> GetByDateAsync(DateTime date, string email);
    Task<Result<DayFocusViewModel>> CreateOrUpdateAsync(DayFocusInputModel model, string email);
    Task<Result> DeleteAsync(Guid id, string email);
}

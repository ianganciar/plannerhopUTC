using PlannerParaLideres.Shared.DTOs.MonthFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.MonthFocusServices;

public interface IMonthFocusService
{
    Task<Result<MonthFocusViewModel>> GetByIdAsync(Guid id, string email);
    Task<Result<List<MonthFocusViewModel>>> GetAllByUserAsync(string email, DateTime referenceDate);
    Task<Result<MonthFocusViewModel>> CreateAsync(MonthFocusInputModel model, string email);
    Task<Result> UpdateAsync(Guid id, MonthFocusInputModel model, string email);
    Task<Result> DeleteAsync(Guid id, string email);
}
using PlannerParaLideres.Shared.DTOs.YearFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.YearFocusServices;

public interface IYearFocusService
{
    Task<Result<YearFocusViewModel>> GetByIdAsync(Guid id, string email);
    Task<Result<List<YearFocusViewModel>>> GetAllByUserAsync(string email, int referenceYear);
    Task<Result<YearFocusViewModel>> CreateAsync(YearFocusInputModel model, string email);
    Task<Result> UpdateAsync(Guid id, YearFocusInputModel model, string email);
    Task<Result> DeleteAsync(Guid id, string email);
}

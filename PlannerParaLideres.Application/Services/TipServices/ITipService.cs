using Microsoft.AspNetCore.Http;
using PlannerParaLideres.Shared.DTOs.TipDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.TipServices
{
    public interface ITipService
    {
        Task<Result<List<TipViewModel>>> GetAllAsync(DateTime startDate, DateTime endDate, TipTypeEnum tipType);
        Task<Result<TipViewModel>> GetByIdAsync(Guid id);
        Task<Result<TipViewModel>> CreateAsync(TipInputModel model);
        Task<Result> UpdateAsync(Guid id, TipInputModel model);
        Task<Result> DeleteAsync(Guid id);
        Task<Result> ProcessTipsFromFileAsync(IFormFile file);
        Task<byte[]> GenerateExcelTemplateAsync();

    }
}

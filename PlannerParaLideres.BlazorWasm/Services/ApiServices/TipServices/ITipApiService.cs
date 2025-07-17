using Microsoft.AspNetCore.Components.Forms;
using PlannerParaLideres.Shared.DTOs.TipDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.TipServices;

public interface ITipApiService
{
    Task<Result<List<TipViewModel>>> GetAllTipsAsync(DateTime startDate, DateTime endDate, TipTypeEnum tipType);
    Task<Result<TipViewModel>> GetTipByIdAsync(Guid id);
    Task<Result<TipViewModel>> CreateTipAsync(TipInputModel model);
    Task<Result> UpdateTipAsync(Guid id, TipInputModel model);
    Task<Result> DeleteTipAsync(Guid id);
    Task<Result> ImportTipsFromFileAsync(IBrowserFile fileContent);
    Task<Stream?> DownloadTemplateExcelAsync();
}
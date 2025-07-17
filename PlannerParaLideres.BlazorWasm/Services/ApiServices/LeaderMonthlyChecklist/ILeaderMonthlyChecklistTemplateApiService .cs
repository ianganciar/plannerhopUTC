using Microsoft.AspNetCore.Components.Forms;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.LeaderMonthlyChecklist;

public interface ILeaderMonthlyChecklistTemplateApiService
{
    Task<Result<List<LeaderMonthlyChecklistTemplateViewModel>>> GetTemplatesForMonthAsync(DateTime? checklistMonth);
    Task<Result> CreateTemplateAsync(CreateChecklistTemplateInputModel model);
    Task<Result> DeleteTemplateAsync(Guid id);
    Task<Result> ImportTemplatesFromFileAsync(IBrowserFile file);
    Task<Result> UpdateTemplateAsync(Guid id, UpdateChecklistItemInputModel model);
    Task<Stream?> DownloadTemplateExcelAsync();
}
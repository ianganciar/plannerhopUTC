using Microsoft.AspNetCore.Http;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.LeaderMonthCheckList;
public interface ILeaderMonthlyChecklistTemplateService
{
    Task<Result<List<LeaderMonthlyChecklistTemplateViewModel>>> GetTemplatesForMonthAsync(DateTime checklistMonth);
    Task<Result> CreateTemplateAsync(CreateChecklistTemplateInputModel model);
    Task<Result> DeleteTemplateAsync(Guid templateId);
    Task<Result> ProcessTemplatesFromFileAsync(IFormFile file);
    Task<Result> UpdateTemplateAsync(Guid id, UpdateChecklistItemInputModel model);
    Task<byte[]> GenerateExcelTemplateAsync();
}
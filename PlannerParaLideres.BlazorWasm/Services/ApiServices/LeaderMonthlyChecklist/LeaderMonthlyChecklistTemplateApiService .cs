using Microsoft.AspNetCore.Components.Forms;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.LeaderMonthlyChecklist;

public class LeaderMonthlyChecklistTemplateApiService : ILeaderMonthlyChecklistTemplateApiService
{
    private readonly IBaseApiService _baseApiService;

    public LeaderMonthlyChecklistTemplateApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<List<LeaderMonthlyChecklistTemplateViewModel>>> GetTemplatesForMonthAsync(DateTime? checklistMonth)
    {
        return await _baseApiService.GetAsync<List<LeaderMonthlyChecklistTemplateViewModel>>(
     $"leadermonthlychecklisttemplate?month={checklistMonth:O}");
    }

    public async Task<Result> CreateTemplateAsync(CreateChecklistTemplateInputModel model)
    {
        return await _baseApiService.PostAsync("leadermonthlychecklisttemplate", model);
    }

    public async Task<Result> DeleteTemplateAsync(Guid id)
    {
        return await _baseApiService.DeleteAsync($"leadermonthlychecklisttemplate/{id}");
    }

    public async Task<Result> ImportTemplatesFromFileAsync(IBrowserFile file)
    {
        var content = new MultipartFormDataContent();
        var fileStream = file.OpenReadStream(maxAllowedSize: 10_485_760); // Limite de 10 MB
        var fileContent = new StreamContent(fileStream);
        content.Add(fileContent, "file", file.Name);

        return await _baseApiService.PostMultipartAsync("leadermonthlychecklisttemplate/import", content);
    }

    public async Task<Result> UpdateTemplateAsync(Guid id, UpdateChecklistItemInputModel model)
    {
        return await _baseApiService.PutAsync($"leadermonthlychecklisttemplate/{id}", model);
    }

    public async Task<Stream?> DownloadTemplateExcelAsync()
    {
        return await _baseApiService.GetFileAsync("leadermonthlychecklisttemplate/download-template");
    }

}
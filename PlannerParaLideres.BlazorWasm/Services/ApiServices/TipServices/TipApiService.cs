using Microsoft.AspNetCore.Components.Forms;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.TipDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.TipServices;

public class TipApiService : ITipApiService
{
    private readonly IBaseApiService _baseApiService;

    public TipApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<List<TipViewModel>>> GetAllTipsAsync(DateTime startDate, DateTime endDate, TipTypeEnum tipType)
    {
        var url = $"tips?startDate={startDate:O}&endDate={endDate:O}&tipType={tipType}";
        return await _baseApiService.GetAsync<List<TipViewModel>>(url);
    }

    public async Task<Result<TipViewModel>> GetTipByIdAsync(Guid id)
    {
        return await _baseApiService.GetAsync<TipViewModel>($"tips/{id}");
    }

    public async Task<Result<TipViewModel>> CreateTipAsync(TipInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<TipInputModel, TipViewModel>("tips", model);
    }

    public async Task<Result> UpdateTipAsync(Guid id, TipInputModel model)
    {
        return await _baseApiService.PutAsync($"tips/{id}", model);
    }

    public async Task<Result> DeleteTipAsync(Guid id)
    {
        return await _baseApiService.DeleteAsync($"tips/{id}");
    }

    public async Task<Result> ImportTipsFromFileAsync(IBrowserFile file)
    {
        var content = new MultipartFormDataContent();
        var fileStream = file.OpenReadStream(maxAllowedSize: 10_485_760); // 10 MB limite
        var fileContent = new StreamContent(fileStream);
        content.Add(fileContent, "file", file.Name);

        // Use o MultipartFormDataContent ao invés de fileContent
        return await _baseApiService.PostMultipartAsync("tips/import", content);
    }

    public async Task<Stream?> DownloadTemplateExcelAsync()
    {
        return await _baseApiService.GetFileAsync("tips/download-template");
    }

}
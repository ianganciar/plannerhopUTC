using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net.Http.Headers;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.TeamBuildingFileServices;

public class TeamBuildingFileApiService : ITeamBuildingFileApiService
{
    private readonly IBaseApiService _baseApiService;

    public TeamBuildingFileApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result> UploadFileAsync(TeamBuildingFileUploadModel model)
    {
        try
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Title), "Title");
            content.Add(new StringContent(model.ReferenceDate!.Value.ToString("o")), "ReferenceDate");

            if (model.File is not null)
            {
                var stream = model.File.OpenReadStream(10_000_000);
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.File.ContentType);
                content.Add(fileContent, "File", model.File.Name);
            }

            return await _baseApiService.PostMultipartAsync("team-building/upload", content);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Erro ao enviar arquivo: {ex.Message}");
        }
    }

    public async Task<Result<List<TeamBuildingFileViewModel>>> GetFilesByMonthAsync(DateTime referenceDate)
    {
        try
        {
            var url = $"team-building?date={referenceDate:O}";
            return await _baseApiService.GetAsync<List<TeamBuildingFileViewModel>>(url);
        }
        catch (Exception ex)
        {
            return Result.Failure<List<TeamBuildingFileViewModel>>($"Erro ao buscar arquivos: {ex.Message}");
        }
    }

    public async Task<Result> DeleteFileAsync(Guid id)
    {
        try
        {
            var url = $"team-building/{id}";
            return await _baseApiService.DeleteAsync(url);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Erro ao excluir arquivo: {ex.Message}");
        }
    }

}

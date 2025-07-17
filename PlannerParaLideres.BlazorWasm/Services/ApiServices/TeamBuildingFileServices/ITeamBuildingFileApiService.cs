using PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.TeamBuildingFileServices;

public interface ITeamBuildingFileApiService
{
    Task<Result<List<TeamBuildingFileViewModel>>> GetFilesByMonthAsync(DateTime referenceDate);
    Task<Result> UploadFileAsync(TeamBuildingFileUploadModel model);
    Task<Result> DeleteFileAsync(Guid id);
}

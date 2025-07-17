using PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.TeamBuildingFileServices;
public interface ITeamBuildingFileService
{
    Task<Result> UploadAsync(TeamBuildingFileInputModel model);
    Task<Result<List<TeamBuildingFileViewModel>>> GetByMonthAsync(DateTime referenceDate);
    Task<Result> DeleteAsync(Guid id);
}
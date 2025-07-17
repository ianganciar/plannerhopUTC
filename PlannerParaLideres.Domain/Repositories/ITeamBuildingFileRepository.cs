using PlannerParaLideres.Domain.Entities.TeamBuilding;

namespace PlannerParaLideres.Domain.Repositories;
public interface ITeamBuildingFileRepository
{
    Task<List<TeamBuildingFile>> GetByMonthAsync(DateTime referenceDate);
    Task<TeamBuildingFile?> GetByIdAsync(Guid id);
    Task AddAsync(TeamBuildingFile file);

    void Delete(TeamBuildingFile file);
}

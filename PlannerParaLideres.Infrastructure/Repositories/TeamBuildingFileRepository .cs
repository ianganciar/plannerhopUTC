using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.TeamBuilding;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class TeamBuildingFileRepository : ITeamBuildingFileRepository
{
    private readonly AppDbContext _context;

    public TeamBuildingFileRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TeamBuildingFile>> GetByMonthAsync(DateTime referenceDate)
    {
        return await _context.TeamBuildingFiles
            .AsNoTracking()
           .Where(f =>
    f.ReferenceDate.HasValue &&
    f.ReferenceDate.Value.Month == referenceDate.Month &&
    f.ReferenceDate.Value.Year == referenceDate.Year)
            .ToListAsync();
    }

    public async Task<TeamBuildingFile?> GetByIdAsync(Guid id)
    {
        return await _context.TeamBuildingFiles.FindAsync(id);
    }

    public async Task AddAsync(TeamBuildingFile file)
    {
        await _context.TeamBuildingFiles.AddAsync(file);
    }

    public void Delete(TeamBuildingFile file)
    {
        _context.TeamBuildingFiles.Remove(file);
    }

}

namespace PlannerParaLideres.Domain.Entities.TeamBuilding;

public class TeamBuildingFile : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime? ReferenceDate { get; set; }
}

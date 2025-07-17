namespace PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
public class PaginatedPendingTasksViewModel
{
    public int TotalCount { get; set; }
    public List<PlannerTaskViewModel> Tasks { get; set; } = new();
}

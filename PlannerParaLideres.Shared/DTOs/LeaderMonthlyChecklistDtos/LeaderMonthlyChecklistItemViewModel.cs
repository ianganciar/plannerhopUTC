using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

namespace PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
public class LeaderMonthlyChecklistItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime ChecklistDate { get; set; }
    public bool IsPredefined { get; set; }

    public List<PlannerTaskViewModel> PlannerTasks { get; set; } = [];
}
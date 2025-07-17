namespace PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
public class AddChecklistItemInputModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ChecklistMonth { get; set; }
    public bool IsCompleted { get; set; } = false;
    public bool IsPredefined { get; set; } = false;
}
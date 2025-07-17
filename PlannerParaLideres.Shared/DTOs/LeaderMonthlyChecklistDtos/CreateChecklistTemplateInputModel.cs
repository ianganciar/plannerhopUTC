namespace PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
public class CreateChecklistTemplateInputModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? ChecklistMonth { get; set; }
}
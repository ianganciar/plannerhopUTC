namespace PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
public class LeaderMonthlyChecklistTemplateViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ChecklistMonth { get; set; }
}
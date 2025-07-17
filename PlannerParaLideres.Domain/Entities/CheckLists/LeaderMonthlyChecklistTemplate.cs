namespace PlannerParaLideres.Domain.Entities.CheckLists;
public class LeaderMonthlyChecklistTemplate : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ChecklistMonth { get; set; } // Mês específico do checklist
}
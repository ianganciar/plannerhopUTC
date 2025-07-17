using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Entities.CheckLists;
public class LeaderMonthlyChecklistItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime ChecklistDate { get; set; }

    public Guid? TemplateId { get; set; } // Relaciona ao template original
    public LeaderMonthlyChecklistTemplate? Template { get; set; }

    public virtual List<PlannerTask> PlannerTasks { get; set; } = [];

    public string UserId { get; set; } = string.Empty;
    public AppUser? User { get; set; }
}

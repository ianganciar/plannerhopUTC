using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Entities.Focuses;
public class YearFocus : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public int ReferenceYear { get; set; }

    // Relacionamento 1:N com PlannerTasks
    public virtual List<PlannerTask> PlannerTasks { get; set; } = [];

    // Relacionamento com Usuário
    public string UserId { get; set; } = string.Empty;
    public virtual AppUser? User { get; set; }
}

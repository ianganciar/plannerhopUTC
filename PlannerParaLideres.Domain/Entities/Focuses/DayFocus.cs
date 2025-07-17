using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Entities.Focuses;

public class DayFocus : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public DateTime ReferenceDate { get; set; } // Representa o dia específico

    // Relacionamento 1:N com PlannerTasks
    //public virtual List<PlannerTask> PlannerTasks { get; set; } = [];

    // Relacionamento com Usuário
    public string UserId { get; set; } = string.Empty;
    public virtual AppUser? User { get; set; }
}

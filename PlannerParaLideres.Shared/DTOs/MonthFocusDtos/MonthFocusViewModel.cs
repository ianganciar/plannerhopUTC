using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

namespace PlannerParaLideres.Shared.DTOs.MonthFocusDtos;

public class MonthFocusViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReferenceDate { get; set; }
    public List<PlannerTaskViewModel> PlannerTasks { get; set; } = [];
}

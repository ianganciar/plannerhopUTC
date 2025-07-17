using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

namespace PlannerParaLideres.Shared.DTOs.YearFocusDtos;

public class YearFocusViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReferenceYear { get; set; }
    public List<PlannerTaskViewModel> PlannerTasks { get; set; } = [];
}

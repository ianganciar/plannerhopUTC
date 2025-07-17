namespace PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

public class PlannerTaskViewModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }

    public DateTime? StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }

    public bool AllDay { get; set; } = false; 
    public bool IsCompleted { get; set; }

    public string Color { get; set; } = "#673AB7";
    public PriorityLevel Priority { get; set; } = PriorityLevel.Nenhuma;
    public TaskTypeEnum TaskType { get; set; } = TaskTypeEnum.PlannerTask;
    
}

namespace PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

public class PlannerTaskInputModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Datas e horários em formato local (frontend envia assim)
    public DateTime StartDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public DateTime? EndDate { get; set; }
    public TimeSpan? EndTime { get; set; }

    public bool AllDay { get; set; } = false;
    public bool IsCompleted { get; set; } = false;

    public string Color { get; set; } = "#FFFFFF";
    public PriorityLevel Priority { get; set; } = PriorityLevel.Nenhuma;
    public TaskTypeEnum TaskType { get; set; } = TaskTypeEnum.PlannerTask;

    // TimeZone do usuário (frontend deve enviar)
    public string TimeZone { get; set; } = "America/Sao_Paulo";

    public Guid? MonthFocusId { get; set; }
    public Guid? YearFocusId { get; set; }
    public Guid? LeaderMonthlyChecklistItemId { get; set; }
}

public enum PriorityLevel
{
    Nenhuma,
    Baixa,
    Média,
    Alta
}

public enum TaskTypeEnum
{
    PlannerTask,
    CoffeeBreak,
    Acknowledge
}
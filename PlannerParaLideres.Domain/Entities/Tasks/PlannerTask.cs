using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Domain.Entities.Tasks;

public class PlannerTask : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public DateTime StartDate { get; private set; }
    public TimeSpan? StartTime { get; private set; }
    public DateTime EndDate { get; private set; }
    public TimeSpan? EndTime { get; private set; }

    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }

    public bool AllDay { get; private set; }
    public bool IsCompleted { get; private set; }
    public string Color { get; private set; } = "#FFFFFF";
    public PriorityLevel Priority { get; private set; } = PriorityLevel.Nenhuma;
    public TaskTypeEnum TaskType { get; private set; } = TaskTypeEnum.PlannerTask;

    // Relacionamentos
    public Recurrence? Recurrence { get; private set; }
    public List<Attendee> Attendees { get; private set; } = [];
    public string UserId { get; private set; }
    public AppUser? User { get; private set; }

    // Propriedades de integração
    public string TimeZone { get; private set; } = "UTC";
    public string Location { get; private set; } = string.Empty;
    public string GoogletaskId { get; private set; } = string.Empty;
    public string MicrosofttaskId { get; private set; } = string.Empty;

    // Integração opcional com MonthFocus
    public Guid? MonthFocusId { get; private set; }
    public MonthFocus? MonthFocus { get; private set; }

    // Relacionamento com o item do checklist (opcional)
    public Guid? LeaderMonthlyChecklistItemId { get; set; }
    public LeaderMonthlyChecklistItem? LeaderMonthlyChecklistItem { get; set; }


    // Integração opcional com YearFocus
    public Guid? YearFocusId { get; private set; }
    public YearFocus? YearFocus { get; private set; }


    //// Integração opcional com DayFocus
    //public Guid? DayFocusId { get; private set; }
    //public DayFocus? DayFocus { get; private set; }

    protected PlannerTask() { }

    public PlannerTask(
        string title,
        string description,
        string color,
        bool isCompleted,
        PriorityLevel priority,
        DateTime startDate,
        DateTime? endDate,
        TimeSpan? startTime,
        TimeSpan? endTime,
        bool allDay,
        string userId,
        TaskTypeEnum taskType,
        Guid? monthFocusId = null,
        Guid? yearFocusId = null,
        Guid? leaderMonthlyChecklistItemId = null)
    {
        Title = title;
        Description = description;
        Color = color;
        IsCompleted = isCompleted;
        Priority = priority;
        UserId = userId;
        TaskType = taskType;
        MonthFocusId = monthFocusId;
        YearFocusId = yearFocusId;
        LeaderMonthlyChecklistItemId = leaderMonthlyChecklistItemId;
        SetDatesAndTimes(startDate, endDate, startTime, endTime, allDay);
    }

    public void SetDatesAndTimes(DateTime startDate, DateTime? endDate, TimeSpan? startTime, TimeSpan? endTime, bool allDay)
    {
        StartDate = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Unspecified);
        EndDate = DateTime.SpecifyKind((endDate ?? startDate).Date, DateTimeKind.Unspecified);

        if (allDay)
        {
            SetAllDay(true);
        }
        else
        {
            StartTime = startTime ?? TimeSpan.Zero;
            EndTime = endTime ?? new TimeSpan(23, 59, 59);
            AllDay = false;
            UpdateDateTime(); // chama aqui para não ser sobrescrito por SetAllDay
        }
    }


    public void SetAllDay(bool isAllDay)
    {
        AllDay = isAllDay;

        if (isAllDay)
        {
            StartTime = TimeSpan.Zero;
            EndTime = new TimeSpan(23, 59, 59);
        }

        UpdateDateTime();
    }

    public void SetCompletionStatus(bool isCompleted)
    {
        IsCompleted = isCompleted;
    }

    public void SetTaskType(TaskTypeEnum taskType)
    {
        TaskType = taskType;
    }


    public void UpdateDetails(string title, string description, string color, PriorityLevel priority, TaskTypeEnum taskType)
    {
        Title = title;
        Description = description;
        Color = color;
        Priority = priority;
        TaskType = taskType;
    }

    private void UpdateDateTime()
    {
        StartDateTime = StartDate.Date.Add(StartTime ?? TimeSpan.Zero);
        EndDateTime = EndDate.Date.Add(EndTime ?? new TimeSpan(23, 59, 59));
    }

    public void AssociateWithMonthFocus(Guid monthFocusId)
    {
        MonthFocusId = monthFocusId;
    }

    public void RemoveMonthFocus()
    {
        MonthFocusId = null;
    }

    public void SetGoogleTaskId(string googleEventId)
    {
        GoogletaskId = googleEventId;
    }

    public void SetMicrosoftTaskId(string microsoftEventId)
    {
        MicrosofttaskId = microsoftEventId;
    }
}

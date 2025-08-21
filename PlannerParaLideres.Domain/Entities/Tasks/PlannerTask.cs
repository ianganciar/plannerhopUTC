using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Domain.Entities.Tasks;

public class PlannerTask : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    // IMPORTANTE: Todas as datas/horários são armazenados em UTC
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public DateTime StartDateTimeUtc { get; private set; }
    public DateTime EndDateTimeUtc { get; private set; }

    public bool AllDay { get; private set; }
    public bool IsCompleted { get; private set; }
    public string Color { get; private set; } = "#FFFFFF";
    public PriorityLevel Priority { get; private set; } = PriorityLevel.Nenhuma;
    public TaskTypeEnum TaskType { get; private set; } = TaskTypeEnum.PlannerTask;

    // TimeZone do usuário (para conversões corretas)
    public string UserTimeZone { get; private set; } = "America/Sao_Paulo";

    // Relacionamentos
    public Recurrence? Recurrence { get; private set; }
    public List<Attendee> Attendees { get; private set; } = [];
    public string UserId { get; private set; }
    public AppUser? User { get; private set; }

    // Propriedades de integração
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

    protected PlannerTask() { }

    public PlannerTask(
        string title,
        string description,
        string color,
        bool isCompleted,
        PriorityLevel priority,
        DateTime startDateLocal,
        DateTime? endDateLocal,
        TimeSpan? startTimeLocal,
        TimeSpan? endTimeLocal,
        bool allDay,
        string userId,
        TaskTypeEnum taskType,
        string userTimeZone = "America/Sao_Paulo",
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
        UserTimeZone = userTimeZone;
        MonthFocusId = monthFocusId;
        YearFocusId = yearFocusId;
        LeaderMonthlyChecklistItemId = leaderMonthlyChecklistItemId;

        SetDatesAndTimes(startDateLocal, endDateLocal, startTimeLocal, endTimeLocal, allDay, userTimeZone);
    }

    public void SetDatesAndTimes(DateTime startDateLocal, DateTime? endDateLocal, TimeSpan? startTimeLocal, TimeSpan? endTimeLocal, bool allDay, string userTimeZone = "America/Sao_Paulo")
    {
        UserTimeZone = userTimeZone;
        AllDay = allDay;

        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(userTimeZone);

        if (allDay)
        {
            // Para eventos all-day, armazenar como UTC mantendo a data
            var startLocal = DateTime.SpecifyKind(startDateLocal.Date, DateTimeKind.Unspecified);
            var endLocal = DateTime.SpecifyKind((endDateLocal ?? startDateLocal).Date, DateTimeKind.Unspecified);

            // Converter para UTC (início do dia no fuso local)
            StartDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, timeZoneInfo);
            EndDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal.AddDays(1).AddTicks(-1), timeZoneInfo); // Fim do dia

            StartDateUtc = StartDateTimeUtc.Date;
            EndDateUtc = EndDateTimeUtc.Date;
        }
        else
        {
            var startLocal = startDateLocal.Date.Add(startTimeLocal ?? TimeSpan.Zero);
            var endLocal = (endDateLocal ?? startDateLocal).Date.Add(endTimeLocal ?? new TimeSpan(23, 59, 59));

            // Converter para UTC
            StartDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(startLocal, DateTimeKind.Unspecified), timeZoneInfo);
            EndDateTimeUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(endLocal, DateTimeKind.Unspecified), timeZoneInfo);

            StartDateUtc = StartDateTimeUtc.Date;
            EndDateUtc = EndDateTimeUtc.Date;
        }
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

    // Métodos para conversão para o frontend
    public DateTime GetStartDateLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        return TimeZoneInfo.ConvertTimeFromUtc(StartDateTimeUtc, timeZoneInfo).Date;
    }

    public DateTime GetEndDateLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        return TimeZoneInfo.ConvertTimeFromUtc(EndDateTimeUtc, timeZoneInfo).Date;
    }

    public TimeSpan GetStartTimeLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        if (AllDay) return TimeSpan.Zero;

        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        return TimeZoneInfo.ConvertTimeFromUtc(StartDateTimeUtc, timeZoneInfo).TimeOfDay;
    }

    public TimeSpan GetEndTimeLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        if (AllDay) return new TimeSpan(23, 59, 59);

        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        return TimeZoneInfo.ConvertTimeFromUtc(EndDateTimeUtc, timeZoneInfo).TimeOfDay;
    }

    public DateTime GetStartDateTimeLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        var localDateTime = TimeZoneInfo.ConvertTimeFromUtc(StartDateTimeUtc, timeZoneInfo);

        if (AllDay)
            return localDateTime.Date; // 00:00:00 do dia

        return localDateTime;
    }

    public DateTime GetEndDateTimeLocal(string targetTimeZone = "America/Sao_Paulo")
    {
        var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(targetTimeZone);
        var localDateTime = TimeZoneInfo.ConvertTimeFromUtc(EndDateTimeUtc, timeZoneInfo);

        if (AllDay)
            return localDateTime.Date.AddDays(1).AddTicks(-1); // 23:59:59.999 do dia

        return localDateTime;
    }
}
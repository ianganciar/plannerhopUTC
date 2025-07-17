namespace PlannerParaLideres.Domain.Entities.Tasks;
public class Recurrence : BaseEntity
{
    public RecurrenceFrequencyEnum Frequency { get; set; }
    public int Interval { get; set; }
    public List<DayOfWeek> DaysOfWeek { get; set; } = [];
    public int? Count { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? Until { get; set; }

    // Relationships
    public Guid PlannerTaskId { get; set; }
    public PlannerTask? PlannerTask { get; set; }

    public Recurrence()
    {

    }

    // Conversão para o formato RRULE (Google Calendar)
    public string ToGoogleRecurrence()
    {
        var rule = $"FREQ={Frequency.ToString().ToUpper()};INTERVAL={Interval}";

        if (DaysOfWeek.Any())
        {
            var googleDays = DaysOfWeek.Select(d => d.ToString().Substring(0, 2).ToUpper()); // MO, TU, etc.
            rule += $";BYDAY={string.Join(",", googleDays)}";
        }

        if (Count.HasValue)
            rule += $";COUNT={Count}";

        if (Until.HasValue)
            rule += $";UNTIL={Until.Value:yyyyMMdd'T'HHmmss'Z'}";

        return rule;
    }

    // Conversão para o formato JSON (Microsoft Calendar)
    public object ToMicrosoftRecurrence()
    {
        return new
        {
            pattern = new
            {
                type = Frequency.ToString().ToLower(),
                interval = Interval,
                daysOfWeek = DaysOfWeek.Select(d => d.ToString().ToLower()).ToList()
            },
            range = new
            {
                type = Until.HasValue ? "endDate" : "noEnd",
                startDate = StartDate.ToString("yyyy-MM-dd"),
                endDate = Until?.ToString("yyyy-MM-dd")
            }
        };
    }
}
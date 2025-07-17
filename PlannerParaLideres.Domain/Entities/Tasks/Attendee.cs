namespace PlannerParaLideres.Domain.Entities.Tasks;
public class Attendee : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsOptional { get; set; }
    public string ResponseStatus { get; set; } = string.Empty;

    // Relationships
    public Guid PlannerTaskId { get; set; }
    public PlannerTask? PlannerTask { get; set; }

    public Attendee()
    {
        
    }
}
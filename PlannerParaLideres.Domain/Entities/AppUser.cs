using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Entities.Microsoft;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Domain.Entities;
public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginDate { get; set; }

    // Relationships
    public List<PlannerTask> PlannerTasks { get; set; } = [];
    public GoogleCalendarCredential? GoogleCredential { get; set; }
    public MicrosoftCalendarCredential? MicrosoftCredential { get; set; }

}

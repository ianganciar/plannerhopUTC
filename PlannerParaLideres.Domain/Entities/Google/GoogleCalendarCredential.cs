namespace PlannerParaLideres.Domain.Entities.Google;
public class GoogleCalendarCredential : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
    public string GoogleEmail { get; set; } = string.Empty;
    public string? SyncToken { get; set; }

    public AppUser? User { get; set; }
}

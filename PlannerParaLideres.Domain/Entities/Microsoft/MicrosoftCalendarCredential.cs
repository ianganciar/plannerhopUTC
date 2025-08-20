namespace PlannerParaLideres.Domain.Entities.Microsoft;
public class MicrosoftCalendarCredential : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
    public string MicrosoftEmail { get; set; } = string.Empty;
    public string? MicrosoftDeltaToken { get; set; }

    public AppUser? User { get; set; }
}
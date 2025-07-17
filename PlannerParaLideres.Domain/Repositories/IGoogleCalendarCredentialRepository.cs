using PlannerParaLideres.Domain.Entities.Google;

namespace PlannerParaLideres.Domain.Repositories;
public interface IGoogleCalendarCredentialRepository
{
    Task<GoogleCalendarCredential?> GetByUserIdAsync(string userId);
    Task AddOrUpdateAsync(GoogleCalendarCredential credential);
    Task DeleteByUserIdAsync(string userId);

}

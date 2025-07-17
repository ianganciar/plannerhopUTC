using PlannerParaLideres.Domain.Entities.Microsoft;

namespace PlannerParaLideres.Domain.Repositories;
public interface IMicrosoftCalendarCredentialRepository
{
    Task<MicrosoftCalendarCredential?> GetByUserIdAsync(string userId);
    Task AddOrUpdateAsync(MicrosoftCalendarCredential credential);
    Task DeleteByUserIdAsync(string userId);
}

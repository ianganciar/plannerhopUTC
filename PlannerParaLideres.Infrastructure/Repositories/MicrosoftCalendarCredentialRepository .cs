using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Microsoft;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class MicrosoftCalendarCredentialRepository : IMicrosoftCalendarCredentialRepository
{
    private readonly AppDbContext _context;
    public MicrosoftCalendarCredentialRepository(AppDbContext context) => _context = context;

    public async Task<MicrosoftCalendarCredential?> GetByUserIdAsync(string userId) =>
        await _context.MicrosoftCalendarCredentials.FirstOrDefaultAsync(x => x.UserId == userId);

    public async Task AddOrUpdateAsync(MicrosoftCalendarCredential credential)
    {
        var existing = await GetByUserIdAsync(credential.UserId);
        if (existing == null)
            await _context.MicrosoftCalendarCredentials.AddAsync(credential);
        else
        {
            existing.AccessToken = credential.AccessToken;
            existing.RefreshToken = credential.RefreshToken;
            existing.Expiration = credential.Expiration;
            existing.MicrosoftEmail = credential.MicrosoftEmail;
        }
    }

    public async Task DeleteByUserIdAsync(string userId)
    {
        var credential = await GetByUserIdAsync(userId);
        if (credential != null)
            _context.MicrosoftCalendarCredentials.Remove(credential);
    }
}

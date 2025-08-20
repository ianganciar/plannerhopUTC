using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class GoogleCalendarCredentialRepository : IGoogleCalendarCredentialRepository
{
    private readonly AppDbContext _context;
    public GoogleCalendarCredentialRepository(AppDbContext context) => _context = context;

    public async Task<GoogleCalendarCredential?> GetByUserIdAsync(string userId) =>
        await _context.GoogleCalendarCredentials.FirstOrDefaultAsync(x => x.UserId == userId);

    public async Task AddOrUpdateAsync(GoogleCalendarCredential credential)
    {
        var existing = await GetByUserIdAsync(credential.UserId);
        if (existing == null)
            await _context.GoogleCalendarCredentials.AddAsync(credential);
        else
        {
            existing.AccessToken = credential.AccessToken;
            existing.RefreshToken = credential.RefreshToken;
            existing.Expiration = credential.Expiration;
            existing.GoogleEmail = credential.GoogleEmail;
            existing.SyncToken = credential.SyncToken;
        }
    }

    public async Task DeleteByUserIdAsync(string userId)
    {
        var credential = await _context.GoogleCalendarCredentials
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (credential != null)
        {
            _context.GoogleCalendarCredentials.Remove(credential);
        }
    }

}

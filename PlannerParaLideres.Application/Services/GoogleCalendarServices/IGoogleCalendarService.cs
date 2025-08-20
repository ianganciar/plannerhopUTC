using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.GoogleCalendarServices;
public interface IGoogleCalendarService
{
    Task CreateGoogleEventAsync(PlannerTask task, AppUser user);
    Task UpdateGoogleEventAsync(PlannerTask task, AppUser user);
    Task DeleteGoogleEventAsync(PlannerTask task, AppUser user);
    Task<Result> SyncEventsFromGoogleCalendarAsync(AppUser user);

}
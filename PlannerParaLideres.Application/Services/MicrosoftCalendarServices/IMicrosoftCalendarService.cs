using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Application.Services.MicrosoftCalendarServices;

public interface IMicrosoftCalendarService
{
    Task CreateMicrosoftEventAsync(PlannerTask task, AppUser user);
    Task UpdateMicrosoftEventAsync(PlannerTask task, AppUser user);
    Task DeleteMicrosoftEventAsync(PlannerTask task, AppUser user);
}
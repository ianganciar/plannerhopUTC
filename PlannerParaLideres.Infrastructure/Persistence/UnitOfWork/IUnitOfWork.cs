using PlannerParaLideres.Domain.Repositories;

namespace PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
public interface IUnitOfWork : IDisposable
{
    IPlannerTaskRepository PlannerTaskRepository { get; }
    ILeaderMonthlyChecklistTemplateRepository LeaderMonthlyChecklistTemplateRepository { get; }
    ILeaderMonthlyChecklistItemRepository LeaderMonthlyChecklistItemRepository { get; }
    ITipRepository TipRepository { get; } 
    IMonthFocusRepository MonthFocusRepository { get; }
    IYearFocusRepository YearFocusRepository { get; }
    IDayFocusRepository DayFocusRepository { get; }
    ITeamBuildingFileRepository TeamBuildingFileRepository { get; }
    IGoogleCalendarCredentialRepository GoogleCalendarCredentialRepository { get; }
    IMicrosoftCalendarCredentialRepository MicrosoftCalendarCredentialRepository { get; }



    Task<int> SaveChangesAsync();
}

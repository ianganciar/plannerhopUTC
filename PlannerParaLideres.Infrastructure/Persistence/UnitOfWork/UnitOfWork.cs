using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;
using PlannerParaLideres.Infrastructure.Repositories;

namespace PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    // Repositórios existentes
    private IPlannerTaskRepository _plannerTaskRepository;
    private ILeaderMonthlyChecklistTemplateRepository _leaderMonthlyChecklistTemplateRepository;
    private ILeaderMonthlyChecklistItemRepository _leaderMonthlyChecklistItemRepository;
    private ITipRepository _tipRepository;
    private IMonthFocusRepository _monthFocusRepository;
    private IYearFocusRepository _yearFocusRepository;
    private IDayFocusRepository _dayFocusRepository;
    private ITeamBuildingFileRepository _teamBuildingFileRepository;
    private IGoogleCalendarCredentialRepository _googleCalendarCredentialRepository;
    private IMicrosoftCalendarCredentialRepository _microsoftCalendarCredentialRepository;


    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }


    // Repositorio Microsoft Credentials
    public IMicrosoftCalendarCredentialRepository MicrosoftCalendarCredentialRepository =>
        _microsoftCalendarCredentialRepository ??= new MicrosoftCalendarCredentialRepository(_context);

    // Repositorio Google Credentials
    public IGoogleCalendarCredentialRepository GoogleCalendarCredentialRepository =>
        _googleCalendarCredentialRepository ??= new GoogleCalendarCredentialRepository(_context);

    // Repositório de Tasks
    public IPlannerTaskRepository PlannerTaskRepository =>
        _plannerTaskRepository ??= new PlannerTaskRepository(_context);

    // Repositório de Templates de Checklists (Admin)
    public ILeaderMonthlyChecklistTemplateRepository LeaderMonthlyChecklistTemplateRepository =>
        _leaderMonthlyChecklistTemplateRepository ??= new LeaderMonthlyChecklistTemplateRepository(_context);

    // Repositório de Itens de Checklists dos Usuários
    public ILeaderMonthlyChecklistItemRepository LeaderMonthlyChecklistItemRepository =>
        _leaderMonthlyChecklistItemRepository ??= new LeaderMonthlyChecklistItemRepository(_context);

    
    public ITeamBuildingFileRepository TeamBuildingFileRepository =>
        _teamBuildingFileRepository ??= new TeamBuildingFileRepository(_context);


    // Novo Repositório de Dicas
    public ITipRepository TipRepository =>
        _tipRepository ??= new TipRepository(_context);

    public IMonthFocusRepository MonthFocusRepository =>
       _monthFocusRepository ??= new MonthFocusRepository(_context);
  
    public IYearFocusRepository YearFocusRepository =>
        _yearFocusRepository ??= new YearFocusRepository(_context);

    public IDayFocusRepository DayFocusRepository =>
       _dayFocusRepository ??= new DayFocusRepository(_context);


    // Salva alterações no banco de dados
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    // Libera recursos
    public void Dispose()
    {
        _context.Dispose();
    }
}

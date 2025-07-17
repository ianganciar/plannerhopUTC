using PlannerParaLideres.Domain.Entities.CheckLists;

namespace PlannerParaLideres.Domain.Repositories;
public interface ILeaderMonthlyChecklistTemplateRepository
{
    Task<List<LeaderMonthlyChecklistTemplate>> GetTemplatesForMonthAsync(DateTime checklistMonth);
    Task<LeaderMonthlyChecklistTemplate?> GetTemplateByIdAsync(Guid id);
    Task AddTemplateAsync(LeaderMonthlyChecklistTemplate template);
    Task UpdateTemplateAsync(LeaderMonthlyChecklistTemplate template);
    Task DeleteTemplateAsync(Guid id);
    Task AddTemplatesBulkAsync(List<LeaderMonthlyChecklistTemplate> templates);

}

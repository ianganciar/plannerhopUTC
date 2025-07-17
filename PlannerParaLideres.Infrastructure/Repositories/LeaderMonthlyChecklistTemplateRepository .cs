using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories;
public class LeaderMonthlyChecklistTemplateRepository : ILeaderMonthlyChecklistTemplateRepository
{
    private readonly AppDbContext _context;

    public LeaderMonthlyChecklistTemplateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaderMonthlyChecklistTemplate>> GetTemplatesForMonthAsync(DateTime checklistMonth)
    {
        return await _context.LeaderMonthlyChecklistTemplates
            .Where(t => t.ChecklistMonth.Month == checklistMonth.Month && t.ChecklistMonth.Year == checklistMonth.Year).ToListAsync();
    }

    public async Task<LeaderMonthlyChecklistTemplate?> GetTemplateByIdAsync(Guid id)
    {
        return await _context.LeaderMonthlyChecklistTemplates.FindAsync(id);
    }

    public async Task AddTemplateAsync(LeaderMonthlyChecklistTemplate template)
    {
        _context.LeaderMonthlyChecklistTemplates.Add(template);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTemplateAsync(LeaderMonthlyChecklistTemplate template)
    {
        _context.LeaderMonthlyChecklistTemplates.Update(template);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTemplateAsync(Guid id)
    {
        var template = await GetTemplateByIdAsync(id);
        if (template != null)
        {
            template.Delete();
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddTemplatesBulkAsync(List<LeaderMonthlyChecklistTemplate> templates)
    {
        await _context.LeaderMonthlyChecklistTemplates.AddRangeAsync(templates);
    }

}
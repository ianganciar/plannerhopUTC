using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Tips;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories
{
    public class TipRepository : ITipRepository
    {
        private readonly AppDbContext _context;

        public TipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tip?> GetByIdAsync(Guid id)
        {
            return await _context.Tips
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Tip>> GetAllAsync(DateTime startDate, DateTime endDate, TipTypeEnum tipType)
        {
            var query = _context.Tips
                .AsNoTracking()
                .Where(t => t.ReferenceDate >= startDate.Date && t.ReferenceDate <= endDate.Date && t.TipType == tipType);
                      

            return await query.OrderBy(t => t.ReferenceDate).ToListAsync();
        }

        public async Task AddAsync(Tip newTip)
        {
            await _context.Tips.AddAsync(newTip);
        }

        public async Task AddBulkAsync(List<Tip> tips)
        {
            await _context.Tips.AddRangeAsync(tips);
        }

        public async Task UpdateAsync(Tip updatedTip)
        {
            var existingTip = await _context.Tips.FirstOrDefaultAsync(e => e.Id == updatedTip.Id);

            if (existingTip != null)
            {
                _context.Entry(existingTip).CurrentValues.SetValues(updatedTip);
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var tip = await _context.Tips.FindAsync(id);
            if (tip == null) return false;

            _context.Tips.Remove(tip);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Tip?> GetByTitleAndReferenceDateAsync(string title, DateTime referenceDate)
        {
            return await _context.Tips
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Title == title && t.ReferenceDate.Date == referenceDate.Date);
        }

    }
}

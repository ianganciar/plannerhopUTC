using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.Data;

namespace PlannerParaLideres.Infrastructure.Repositories
{
    public class PlannerTaskRepository : IPlannerTaskRepository
    {
        private readonly AppDbContext _context;

        public PlannerTaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PlannerTask?> GetByGoogleEventIdAsync(string googleEventId, string userId)
        {
            return await _context.PlannerTasks
                .Where(t => t.GoogletaskId == googleEventId && t.UserId == userId)
                .FirstOrDefaultAsync();
        }

        public async Task<PlannerTask?> GetByMicrosoftEventIdAsync(string eventId, string userId)
        {
            return await _context.PlannerTasks
                .FirstOrDefaultAsync(p => p.MicrosofttaskId == eventId && p.UserId == userId);
        }


        public async Task<PlannerTask?> GetByIdAsync(Guid id, string userId)
        {
            return await _context.PlannerTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task<PlannerTask?> GetByIdIgnoringFiltersAsync(Guid id, string userId)
        {
            return await _context.PlannerTasks
                .AsNoTracking()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task<List<PlannerTask>> GetAllAsync(string userId, DateTime startDate, DateTime endDate, TaskTypeEnum? taskType = null)
        {
            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                            ((x.StartDate >= startDate.Date && x.StartDate <= endDate.Date) ||
                             (x.EndDate >= startDate.Date && x.EndDate <= endDate.Date) ||
                             (x.StartDate < startDate.Date && x.EndDate.Date > endDate.Date)));

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query.OrderBy(x => x.StartTime).ToListAsync();
        }

        public async Task AddAsync(PlannerTask newTask)
        {
            await _context.PlannerTasks.AddAsync(newTask);
        }

        public async Task UpdateAsync(PlannerTask updatedTask)
        {
            var existingTask = await _context.PlannerTasks
                .FirstOrDefaultAsync(e => e.Id == updatedTask.Id);

            if (existingTask != null)
            {
                _context.Entry(existingTask).CurrentValues.SetValues(updatedTask);
            }
        }

        public async Task RestoreAsync(PlannerTask updatedTask)
        {
            var existingTask = await _context.PlannerTasks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == updatedTask.Id);

            if (existingTask != null)
            {
                _context.Entry(existingTask).CurrentValues.SetValues(updatedTask);
            }
        }

        public async Task<int> GetTotalPendingTasksCountAsync(string userId, TaskTypeEnum? taskType = null)
        {
            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.EndDate < DateTime.Today && !x.IsCompleted);

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query.CountAsync();
        }

        public async Task<List<PlannerTask>> GetPendingTasksAsync(string userId, int page, int pageSize, TaskTypeEnum? taskType = null)
        {
            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.EndDate < DateTime.Today && !x.IsCompleted);

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query
                .OrderByDescending(x => x.EndTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}

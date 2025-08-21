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

        public async Task<List<PlannerTask>> GetAllAsync(
            string userId,
            DateTime startDateUtc,
            DateTime endDateUtc,
            TaskTypeEnum? taskType = null)
        {
            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                            // Eventos que intersectam com o período solicitado
                            ((x.StartDateTimeUtc >= startDateUtc && x.StartDateTimeUtc <= endDateUtc) ||
                             (x.EndDateTimeUtc >= startDateUtc && x.EndDateTimeUtc <= endDateUtc) ||
                             (x.StartDateTimeUtc < startDateUtc && x.EndDateTimeUtc > endDateUtc)));

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query.OrderBy(x => x.StartDateTimeUtc).ToListAsync();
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
            var todayUtc = DateTime.UtcNow.Date;

            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           x.EndDateTimeUtc < todayUtc &&
                           !x.IsCompleted);

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query.CountAsync();
        }

        public async Task<List<PlannerTask>> GetPendingTasksAsync(
            string userId,
            int page,
            int pageSize,
            TaskTypeEnum? taskType = null)
        {
            var todayUtc = DateTime.UtcNow.Date;

            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           x.EndDateTimeUtc < todayUtc &&
                           !x.IsCompleted);

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query
                .OrderByDescending(x => x.EndDateTimeUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<PlannerTask>> GetTasksByDateRangeUtcAsync(
            string userId,
            DateTime startUtc,
            DateTime endUtc)
        {
            return await _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           x.StartDateTimeUtc >= startUtc &&
                           x.EndDateTimeUtc <= endUtc)
                .OrderBy(x => x.StartDateTimeUtc)
                .ToListAsync();
        }

        public async Task<List<PlannerTask>> GetUpcomingTasksAsync(
            string userId,
            int days = 7,
            TaskTypeEnum? taskType = null)
        {
            var nowUtc = DateTime.UtcNow;
            var futureUtc = nowUtc.AddDays(days);

            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           x.StartDateTimeUtc >= nowUtc &&
                           x.StartDateTimeUtc <= futureUtc &&
                           !x.IsCompleted);

            if (taskType.HasValue)
            {
                query = query.Where(x => x.TaskType == taskType.Value);
            }

            return await query
                .OrderBy(x => x.StartDateTimeUtc)
                .ToListAsync();
        }

        public async Task<List<PlannerTask>> GetTasksForSyncAsync(
            string userId,
            DateTime lastSyncUtc)
        {
            return await _context.PlannerTasks
                .AsNoTracking()
                .IgnoreQueryFilters() // Incluir tarefas deletadas para sincronização
                .Where(x => x.UserId == userId &&
                           x.UpdatedAt > lastSyncUtc)
                .OrderBy(x => x.UpdatedAt)
                .ToListAsync();
        }

        public async Task<bool> HasConflictingTaskAsync(
            string userId,
            DateTime startUtc,
            DateTime endUtc,
            Guid? excludeTaskId = null)
        {
            var query = _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           !x.AllDay && // Não verificar conflitos para eventos all-day
                           !x.IsCompleted &&
                           // Verificar sobreposição de horários
                           ((x.StartDateTimeUtc < endUtc && x.EndDateTimeUtc > startUtc)));

            if (excludeTaskId.HasValue)
            {
                query = query.Where(x => x.Id != excludeTaskId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Dictionary<DateTime, int>> GetTaskCountsByDateAsync(
            string userId,
            DateTime startDateUtc,
            DateTime endDateUtc)
        {
            var tasks = await _context.PlannerTasks
                .AsNoTracking()
                .Where(x => x.UserId == userId &&
                           x.StartDateUtc >= startDateUtc.Date &&
                           x.StartDateUtc <= endDateUtc.Date)
                .GroupBy(x => x.StartDateUtc.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            return tasks.ToDictionary(x => x.Date, x => x.Count);
        }

        // Métodos auxiliares para manutenção
        public async Task<int> CleanupOldDeletedTasksAsync(int daysOld = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-daysOld);

            var tasksToDelete = await _context.PlannerTasks
                .IgnoreQueryFilters()
                .Where(x => !x.IsActive && x.UpdatedAt < cutoffDate)
                .ToListAsync();

            if (tasksToDelete.Any())
            {
                _context.PlannerTasks.RemoveRange(tasksToDelete);
                return tasksToDelete.Count;
            }

            return 0;
        }

        public async Task<List<PlannerTask>> GetOrphanedTasksAsync()
        {
            return await _context.PlannerTasks
                .AsNoTracking()
                .Where(x => !string.IsNullOrEmpty(x.GoogletaskId) ||
                           !string.IsNullOrEmpty(x.MicrosofttaskId))
                .Where(x => x.User == null) // Tarefas sem usuário associado
                .ToListAsync();
        }
    }
}
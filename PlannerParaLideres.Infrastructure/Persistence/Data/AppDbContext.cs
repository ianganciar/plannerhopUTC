using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Entities.Microsoft;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Domain.Entities.TeamBuilding;
using PlannerParaLideres.Domain.Entities.Tips;

namespace PlannerParaLideres.Infrastructure.Persistence.Data;
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<PlannerTask> PlannerTasks { get; set; }
    public DbSet<Recurrence> Recurrences { get; set; }
    public DbSet<LeaderMonthlyChecklistTemplate> LeaderMonthlyChecklistTemplates { get; set; }
    public DbSet<LeaderMonthlyChecklistItem> LeaderMonthlyChecklistItems { get; set; }
    public DbSet<Tip> Tips { get; set; }
    public DbSet<MonthFocus> MonthFocuses { get; set; }
    public DbSet<YearFocus> YearFocuses { get; set; }
    public DbSet<DayFocus> DayFocuses { get; set; }
    public DbSet<TeamBuildingFile> TeamBuildingFiles { get; set; }
    public DbSet<GoogleCalendarCredential> GoogleCalendarCredentials { get; set; }
    public DbSet<MicrosoftCalendarCredential> MicrosoftCalendarCredentials { get; set; }




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PlannerTask>()
        .HasQueryFilter(e => e.IsActive);

        modelBuilder.Entity<MonthFocus>()
        .HasQueryFilter(e => e.IsActive);

        modelBuilder.Entity<LeaderMonthlyChecklistItem>()
        .HasQueryFilter(e => e.IsActive);

        modelBuilder.Entity<LeaderMonthlyChecklistTemplate>()
       .HasQueryFilter(e => e.IsActive);

        modelBuilder.Entity<YearFocus>()
        .HasQueryFilter(e => e.IsActive);
        
        modelBuilder.Entity<DayFocus>()
        .HasQueryFilter(e => e.IsActive)
        .HasIndex(e => new { e.ReferenceDate, e.UserId });


        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

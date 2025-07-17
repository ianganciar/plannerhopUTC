using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class PlannerTaskConfiguration : IEntityTypeConfiguration<PlannerTask>
{
    public void Configure(EntityTypeBuilder<PlannerTask> builder)
    {
        // Chave primária
        builder.HasKey(e => e.Id);

        // Propriedades
        builder.Property(e => e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e => e.Description)
               .HasMaxLength(1000);

        builder.Property(e => e.StartTime)
               .IsRequired();

        builder.Property(e => e.EndTime)
               .IsRequired();

        builder.Property(e => e.TimeZone)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(e => e.GoogletaskId)
               .HasMaxLength(200);

        builder.Property(e => e.MicrosofttaskId)
               .HasMaxLength(200);

        // Relacionamento 1:1 com Recurrence
        builder.HasOne(e => e.Recurrence)
               .WithOne(r => r.PlannerTask)
               .HasForeignKey<Recurrence>(r => r.PlannerTaskId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento 1:N com Attendee
        builder.HasMany(e => e.Attendees)
               .WithOne(a => a.PlannerTask)
               .HasForeignKey(a => a.PlannerTaskId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento com AppUser (proprietário da task)
        builder.HasOne(e => e.User)
               .WithMany(u => u.PlannerTasks)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);     
    }
}
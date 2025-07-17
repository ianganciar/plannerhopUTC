using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class RecurrenceConfiguration : IEntityTypeConfiguration<Recurrence>
{
    public void Configure(EntityTypeBuilder<Recurrence> builder)
    {
        // Chave primária
        builder.HasKey(r => r.Id);

        // Propriedades
        builder.Property(r => r.Frequency)
               .IsRequired();

        builder.Property(r => r.Interval)
               .IsRequired();

        builder.Property(r => r.StartDate)
               .IsRequired();

        builder.Property(r => r.Until)
               .IsRequired(false); // Opcional

        builder.Property(r => r.Count)
               .IsRequired(false); // Opcional

        //// Relacionamento 1:1 com Task (inverso)
        //builder.HasOne(r => r.Task)
        //       .WithOne(e => e.Recurrence)
        //       .HasForeignKey<Recurrence>(r => r.TaskId)
        //       .OnDelete(DeleteBehavior.Cascade);
    }
}

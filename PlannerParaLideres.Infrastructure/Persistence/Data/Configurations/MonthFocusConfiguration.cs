using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class MonthFocusConfiguration : IEntityTypeConfiguration<MonthFocus>
{
    public void Configure(EntityTypeBuilder<MonthFocus> builder)
    {
        // Chave primária
        builder.HasKey(e => e.Id);

        // Propriedades
        builder.Property(e => e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e => e.ReferenceDate)
               .IsRequired();

        // Relacionamento com o Usuário (1:N)
        builder.HasOne(e => e.User)
               .WithMany()
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento 1:N com PlannerTasks (Opcional)
        builder.HasMany(e => e.PlannerTasks)
          .WithOne(t => t.MonthFocus)
          .HasForeignKey(t => t.MonthFocusId)
          .OnDelete(DeleteBehavior.NoAction);
    }
}

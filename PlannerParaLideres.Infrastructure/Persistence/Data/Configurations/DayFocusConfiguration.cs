using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.Focuses;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class DayFocusConfiguration : IEntityTypeConfiguration<DayFocus>
{
    public void Configure(EntityTypeBuilder<DayFocus> builder)
    {
        // Chave primária
        builder.HasKey(e => e.Id);

        // Propriedades
        builder.Property(e => e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e => e.ReferenceDate)
               .IsRequired();

        // Garantir que apenas um DayFocus por dia por usuário seja criado
        builder.HasIndex(e => new { e.ReferenceDate, e.UserId })
               .IsUnique();

        // Relacionamento com o Usuário (1:N)
        builder.HasOne(e => e.User)
               .WithMany()
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        //// Relacionamento 1:N com PlannerTasks (Opcional)
        //builder.HasMany(e => e.PlannerTasks)
        //       .WithOne(t => t.DayFocus)
        //       .HasForeignKey(t => t.DayFocusId)
        //       .OnDelete(DeleteBehavior.NoAction);
    }
}

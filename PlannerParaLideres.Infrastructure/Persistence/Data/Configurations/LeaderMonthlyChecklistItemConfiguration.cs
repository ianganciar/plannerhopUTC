using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.CheckLists;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class LeaderMonthlyChecklistItemConfiguration : IEntityTypeConfiguration<LeaderMonthlyChecklistItem>
{
    public void Configure(EntityTypeBuilder<LeaderMonthlyChecklistItem> builder)
    {
        // Chave primária
        builder.HasKey(e => e.Id);

        // Propriedades
        builder.Property(e => e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e => e.Description)
               .HasMaxLength(1000);

        builder.Property(e => e.IsCompleted)
               .IsRequired();

        builder.Property(e => e.ChecklistDate)
               .IsRequired();

        // Relacionamento com Template
        builder.HasOne(e => e.Template)
               .WithMany()
               .HasForeignKey(e => e.TemplateId)
               .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Usuário
        builder.HasOne(e => e.User)
               .WithMany()
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.PlannerTasks)
       .WithOne(t => t.LeaderMonthlyChecklistItem)
       .HasForeignKey(t => t.LeaderMonthlyChecklistItemId)
       .OnDelete(DeleteBehavior.NoAction);


        // Índice para facilitar buscas por usuário e mês
        builder.HasIndex(e => new { e.UserId, e.ChecklistDate });
    }
}
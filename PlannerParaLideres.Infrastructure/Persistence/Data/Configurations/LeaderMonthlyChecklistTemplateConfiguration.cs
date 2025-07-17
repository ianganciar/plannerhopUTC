using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.CheckLists;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class LeaderMonthlyChecklistTemplateConfiguration : IEntityTypeConfiguration<LeaderMonthlyChecklistTemplate>
{
    public void Configure(EntityTypeBuilder<LeaderMonthlyChecklistTemplate> builder)
    {
        // Chave primária
        builder.HasKey(e => e.Id);

        // Propriedades
        builder.Property(e => e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e => e.Description)
               .HasMaxLength(1000);

        builder.Property(e => e.ChecklistMonth)
               .IsRequired();

        // Índice para facilitar buscas por mês
        builder.HasIndex(e => e.ChecklistMonth);
    }
}
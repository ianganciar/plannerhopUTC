using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.Tasks;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
{
    public void Configure(EntityTypeBuilder<Attendee> builder)
    {
        // Chave primária
        builder.HasKey(a => a.Id);

        // Propriedades
        builder.Property(a => a.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(a => a.Name)
               .HasMaxLength(100);

        builder.Property(a => a.ResponseStatus)
               .HasMaxLength(50);

        //// Relacionamento N:1 com task
        //builder.HasOne(a => a.task)
        //       .WithMany(e => e.Attendees)
        //       .HasForeignKey(a => a.taskid)
        //       .OnDelete(DeleteBehavior.Cascade);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlannerParaLideres.Domain.Entities.Microsoft;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class MicrosoftCalendarCredentialConfiguration : IEntityTypeConfiguration<MicrosoftCalendarCredential>
{
    public void Configure(EntityTypeBuilder<MicrosoftCalendarCredential> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.User)
               .WithOne(u => u.MicrosoftCredential)
               .HasForeignKey<MicrosoftCalendarCredential>(x => x.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.AccessToken).IsRequired();
        builder.Property(x => x.RefreshToken).IsRequired();
        builder.Property(x => x.Expiration).IsRequired();
    }
}

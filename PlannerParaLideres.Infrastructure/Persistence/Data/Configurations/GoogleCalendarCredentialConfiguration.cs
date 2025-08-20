using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Domain.Entities.Google;

namespace PlannerParaLideres.Infrastructure.Persistence.Data.Configurations;
public class GoogleCalendarCredentialConfiguration : IEntityTypeConfiguration<GoogleCalendarCredential>
{
    public void Configure(EntityTypeBuilder<GoogleCalendarCredential> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.User)
               .WithOne(u => u.GoogleCredential)
               .HasForeignKey<GoogleCalendarCredential>(x => x.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.SyncToken).HasMaxLength(512);

        builder.Property(x => x.AccessToken).IsRequired();
        builder.Property(x => x.RefreshToken).IsRequired();
        builder.Property(x => x.Expiration).IsRequired();
    }
}
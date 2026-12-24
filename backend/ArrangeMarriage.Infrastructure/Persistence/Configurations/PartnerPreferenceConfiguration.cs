using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>partner_preferences</c>: at most one row per profile.</summary>
    public sealed class PartnerPreferenceConfiguration : IEntityTypeConfiguration<PartnerPreference>
    {
        public void Configure(EntityTypeBuilder<PartnerPreference> builder)
        {
            builder.ToTable("partner_preferences");
            builder.HasKey(p => p.PreferenceId);

            builder.HasOne(p => p.Profile)
                .WithOne(profile => profile.PartnerPreference)
                .HasForeignKey<PartnerPreference>(p => p.ProfileId);

            builder.Property(p => p.PreferredEducation).HasMaxLength(100);
            builder.Property(p => p.PreferredReligion).HasMaxLength(50);
            builder.Property(p => p.PreferredCaste).HasMaxLength(50);
            builder.Property(p => p.PreferredLocation).HasMaxLength(100);
        }
    }
}

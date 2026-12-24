using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>membership_packages</c>.</summary>
    public sealed class MembershipPackageConfiguration : IEntityTypeConfiguration<MembershipPackage>
    {
        public void Configure(EntityTypeBuilder<MembershipPackage> builder)
        {
            builder.ToTable("membership_packages");
            builder.HasKey(m => m.PackageId);

            builder.Property(m => m.Name).HasMaxLength(50); // Basic, Premium, VIP
            builder.Property(m => m.Price).HasPrecision(10, 2);

            // The list of features is stored as JSON. jsonb makes the database reject malformed JSON, so the API
            // validates it first and answers 400 instead of failing at save time.
            builder.Property(m => m.FeaturesJson).HasColumnName("features").HasColumnType("jsonb");
        }
    }
}

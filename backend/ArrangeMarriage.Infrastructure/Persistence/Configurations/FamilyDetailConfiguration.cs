using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>family_details</c>: at most one row per profile.</summary>
    public sealed class FamilyDetailConfiguration : IEntityTypeConfiguration<FamilyDetail>
    {
        public void Configure(EntityTypeBuilder<FamilyDetail> builder)
        {
            builder.ToTable("family_details");
            builder.HasKey(f => f.FamilyDetailId);

            builder.HasOne(f => f.Profile)
                .WithOne(p => p.FamilyDetail)
                .HasForeignKey<FamilyDetail>(f => f.ProfileId);

            builder.Property(f => f.FatherName).HasMaxLength(100);
            builder.Property(f => f.MotherName).HasMaxLength(100);
            builder.Property(f => f.FamilyType).HasMaxLength(50); // e.g. Nuclear, Joint
        }
    }
}

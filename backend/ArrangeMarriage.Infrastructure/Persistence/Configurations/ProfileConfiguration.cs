using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>profiles</c>: one per user, indexed on the columns matchmaking searches by.</summary>
    public sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.ToTable("profiles");
            builder.HasKey(p => p.ProfileId);

            builder.HasOne(p => p.User)
                .WithOne(u => u.Profile)
                .HasForeignKey<Profile>(p => p.UserId);

            builder.Property(p => p.FullName).HasMaxLength(100);
            builder.Property(p => p.Gender).HasMaxLength(10);
            builder.Property(p => p.Dob).HasColumnType("date"); // a birth date has no time of day or time zone
            builder.Property(p => p.Religion).HasMaxLength(50);
            builder.Property(p => p.CasteCommunity).HasMaxLength(50);
            builder.Property(p => p.MotherTongue).HasMaxLength(50);
            builder.Property(p => p.Education).HasMaxLength(100);
            builder.Property(p => p.Occupation).HasMaxLength(100);
            builder.Property(p => p.City).HasMaxLength(50);
            builder.Property(p => p.State).HasMaxLength(50);
            builder.Property(p => p.Country).HasMaxLength(50);
            builder.Property(p => p.Diet).HasMaxLength(20);

            builder.HasIndex(p => p.Gender);
            builder.HasIndex(p => p.Religion);
            builder.HasIndex(p => p.CasteCommunity);
        }
    }
}

using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>marriage_successes</c>: a match that ended in marriage, and the success fee owed.</summary>
    public sealed class MarriageSuccessConfiguration : IEntityTypeConfiguration<MarriageSuccess>
    {
        public void Configure(EntityTypeBuilder<MarriageSuccess> builder)
        {
            builder.ToTable("marriage_successes");
            builder.HasKey(m => m.SuccessId);

            builder.HasOne(m => m.Bride).WithMany().HasForeignKey(m => m.BrideId);
            builder.HasOne(m => m.Groom).WithMany().HasForeignKey(m => m.GroomId);
            builder.HasOne(m => m.Proposal).WithMany().HasForeignKey(m => m.ProposalId);

            builder.Property(m => m.EngagementDate).HasColumnType("date");
            builder.Property(m => m.MarriageDate).HasColumnType("date");
        }
    }
}

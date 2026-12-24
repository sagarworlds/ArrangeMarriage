using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>meetings</c>: a meeting arranged for a proposal.</summary>
    public sealed class MeetingConfiguration : IEntityTypeConfiguration<Meeting>
    {
        public void Configure(EntityTypeBuilder<Meeting> builder)
        {
            builder.ToTable("meetings");
            builder.HasKey(m => m.MeetingId);

            builder.HasOne(m => m.Proposal).WithMany().HasForeignKey(m => m.ProposalId);
        }
    }
}

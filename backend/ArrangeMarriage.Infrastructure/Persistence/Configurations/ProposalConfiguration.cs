using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>proposals</c>: one member proposing to another.</summary>
    public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
    {
        public void Configure(EntityTypeBuilder<Proposal> builder)
        {
            builder.ToTable("proposals");
            builder.HasKey(p => p.ProposalId);

            builder.HasOne(p => p.Sender).WithMany().HasForeignKey(p => p.SenderId);
            builder.HasOne(p => p.Receiver).WithMany().HasForeignKey(p => p.ReceiverId);

            builder.HasIndex(p => p.Status);
        }
    }
}

using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>payments</c>.</summary>
    public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("payments");
            builder.HasKey(p => p.PaymentId);

            builder.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);

            builder.Property(p => p.Type).HasColumnName("payment_type");
            builder.Property(p => p.TransactionId).HasMaxLength(100);
            builder.Property(p => p.FeeType).HasMaxLength(50); // Registration, Matchmaking, Success

            builder.HasIndex(p => p.UserId);
        }
    }
}

using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>subscriptions</c>: a member's purchase of a membership package.</summary>
    public sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("subscriptions");
            builder.HasKey(s => s.SubscriptionId);

            builder.HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId);
            builder.HasOne(s => s.Package).WithMany().HasForeignKey(s => s.PackageId);

            builder.Property(s => s.StartDate).HasColumnType("date");
            builder.Property(s => s.EndDate).HasColumnType("date");
            builder.Property(s => s.PaymentStatus).HasMaxLength(20); // Paid, Pending, Expired
        }
    }
}

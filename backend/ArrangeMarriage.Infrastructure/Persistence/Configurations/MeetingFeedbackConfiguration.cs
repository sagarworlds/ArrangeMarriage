using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>meeting_feedback</c>: each participant rates a meeting once, from 1 to 5.</summary>
    public sealed class MeetingFeedbackConfiguration : IEntityTypeConfiguration<MeetingFeedback>
    {
        public void Configure(EntityTypeBuilder<MeetingFeedback> builder)
        {
            builder.ToTable("meeting_feedback", table =>
                table.HasCheckConstraint("ck_meeting_feedback_rating", "rating >= 1 AND rating <= 5"));
            builder.HasKey(f => f.FeedbackId);

            builder.HasOne(f => f.Meeting).WithMany().HasForeignKey(f => f.MeetingId);
            builder.HasOne(f => f.User).WithMany().HasForeignKey(f => f.UserId);

            // The API checks this first; the index is the guarantee when two requests race.
            builder.HasIndex(f => new { f.MeetingId, f.UserId }).IsUnique();
        }
    }
}

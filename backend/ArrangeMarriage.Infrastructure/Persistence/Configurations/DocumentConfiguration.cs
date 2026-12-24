using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArrangeMarriage.Infrastructure.Persistence.Configurations
{
    /// <summary>Table <c>documents</c>: identity documents a member uploads for staff to verify.</summary>
    public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable("documents");
            builder.HasKey(d => d.DocumentId);

            builder.HasOne(d => d.User)
                .WithMany(u => u.Documents)
                .HasForeignKey(d => d.UserId);

            builder.Property(d => d.DocumentType).HasMaxLength(50); // e.g. Aadhaar, PAN, Education
        }
    }
}

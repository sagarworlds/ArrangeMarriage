using System;
using System.Linq;
using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Infrastructure.Persistence
{
    /// <summary>
    /// The application's database. Table and column mappings live in <c>Configurations/</c> (one class per entity);
    /// rules that apply to every entity live in <see cref="ConfigureConventions"/>. The database schema is created and
    /// changed only through migrations (see <c>Migrations/</c>).
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Profile> Profiles { get; set; } = null!;
        public DbSet<FamilyDetail> FamilyDetails { get; set; } = null!;
        public DbSet<PartnerPreference> PartnerPreferences { get; set; } = null!;
        public DbSet<Document> Documents { get; set; } = null!;
        public DbSet<MembershipPackage> MembershipPackages { get; set; } = null!;
        public DbSet<Subscription> Subscriptions { get; set; } = null!;
        public DbSet<Proposal> Proposals { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Meeting> Meetings { get; set; } = null!;
        public DbSet<MeetingFeedback> MeetingFeedbacks { get; set; } = null!;
        public DbSet<MarriageSuccess> MarriageSuccesses { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;

        /// <inheritdoc />
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Enums are stored as their names ("Admin", "NeverMarried"), not numbers: readable in SQL, and
            // reordering or inserting enum members can never silently change the meaning of stored rows.
            var domainEnums = typeof(User).Assembly.GetTypes()
                .Where(type => type.IsEnum && type.Namespace == typeof(User).Namespace);
            foreach (var enumType in domainEnums)
            {
                configurationBuilder.Properties(enumType).HaveConversion<string>().HaveMaxLength(32);
            }

            // All timestamps are UTC (see UtcDateTimeConverter).
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();

            // Money: up to 9,999,999,999,999.99. Individual columns can be narrower.
            configurationBuilder.Properties<decimal>().HavePrecision(15, 2);
        }

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}

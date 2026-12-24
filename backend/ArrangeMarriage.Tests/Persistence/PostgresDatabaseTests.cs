using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Infrastructure.Persistence;
using ArrangeMarriage.Tests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ArrangeMarriage.Tests.Persistence
{
    /// <summary>One empty, fully migrated PostgreSQL database shared by <see cref="PostgresDatabaseTests"/>.</summary>
    public sealed class PostgresDatabaseFixture : IDisposable
    {
        private readonly string? _database;

        public PostgresDatabaseFixture()
        {
            if (!PostgresTestServer.IsConfigured) return; // the tests are skipped; nothing to set up

            _database = PostgresTestServer.NewDatabaseName();
            PostgresTestServer.CreateDatabase(_database);
            using var context = NewContext();
            context.Database.Migrate();
        }

        public ApplicationDbContext NewContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>();
            options.UseApplicationDatabase(PostgresTestServer.ConnectionStringFor(_database!));
            return new ApplicationDbContext(options.Options);
        }

        public void Dispose()
        {
            if (_database != null) PostgresTestServer.DropDatabase(_database);
        }
    }

    /// <summary>
    /// What only a real PostgreSQL enforces and the in-memory provider ignores: constraints, column types and
    /// the migrations themselves. Skipped unless <c>TEST_POSTGRES_CONNECTION</c> is set.
    /// </summary>
    public class PostgresDatabaseTests : IClassFixture<PostgresDatabaseFixture>
    {
        private readonly PostgresDatabaseFixture _database;

        public PostgresDatabaseTests(PostgresDatabaseFixture database) => _database = database;

        private static string Unique() => Guid.NewGuid().ToString("N");

        private static User NewUser()
        {
            var id = Unique();
            return new User { Username = $"u_{id}", Email = $"{id}@example.com", PhoneNumber = id[..15], Role = UserRole.Bride, PasswordHash = "x" };
        }

        private static async Task<string> SqlStateOfAsync(Func<Task> action)
        {
            var error = await Assert.ThrowsAsync<DbUpdateException>(action);
            return Assert.IsType<PostgresException>(error.InnerException).SqlState;
        }

        private static async Task<(User First, User Second, Meeting Meeting)> SeedMeetingAsync(ApplicationDbContext context, DateTime? meetingDate = null)
        {
            var first = NewUser();
            var second = NewUser();
            var proposal = new Proposal { SenderId = first.UserId, ReceiverId = second.UserId };
            var meeting = new Meeting { ProposalId = proposal.ProposalId, MeetingDate = meetingDate ?? DateTime.UtcNow.AddDays(2) };
            context.AddRange(first, second, proposal, meeting);
            await context.SaveChangesAsync();
            return (first, second, meeting);
        }

        [PostgresFact]
        public void EveryMigrationIsApplied_AndNothingIsPending()
        {
            using var context = _database.NewContext();

            Assert.Empty(context.Database.GetPendingMigrations());
            Assert.Contains(context.Database.GetAppliedMigrations(), name => name.EndsWith("_InitialCreate"));
        }

        [PostgresTheory]
        [InlineData("username")]
        [InlineData("email")]
        [InlineData("phone")]
        public async Task Username_Email_AndPhoneNumber_MustEachBeUnique(string field)
        {
            await using var context = _database.NewContext();
            var first = NewUser();
            context.Users.Add(first);
            await context.SaveChangesAsync();

            var second = NewUser();
            if (field == "username") second.Username = first.Username;
            if (field == "email") second.Email = first.Email;
            if (field == "phone") second.PhoneNumber = first.PhoneNumber;
            context.Users.Add(second);

            Assert.Equal(PostgresErrorCodes.UniqueViolation, await SqlStateOfAsync(() => context.SaveChangesAsync()));
        }

        [PostgresFact]
        public async Task ForeignKeys_AreEnforced()
        {
            await using var context = _database.NewContext();
            context.Payments.Add(new Payment { UserId = Guid.NewGuid(), Amount = 10m });

            Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, await SqlStateOfAsync(() => context.SaveChangesAsync()));
        }

        [PostgresTheory]
        [InlineData(0)]
        [InlineData(6)]
        public async Task FeedbackRating_OutsideOneToFive_IsRejectedByTheDatabase(int rating)
        {
            await using var context = _database.NewContext();
            var scene = await SeedMeetingAsync(context);
            context.MeetingFeedbacks.Add(new MeetingFeedback { MeetingId = scene.Meeting.MeetingId, UserId = scene.First.UserId, Rating = rating });

            Assert.Equal(PostgresErrorCodes.CheckViolation, await SqlStateOfAsync(() => context.SaveChangesAsync()));
        }

        [PostgresFact]
        public async Task EachParticipant_CanLeaveFeedbackOnlyOncePerMeeting()
        {
            await using var context = _database.NewContext();
            var scene = await SeedMeetingAsync(context);
            context.MeetingFeedbacks.Add(new MeetingFeedback { MeetingId = scene.Meeting.MeetingId, UserId = scene.First.UserId, Rating = 5 });
            await context.SaveChangesAsync();

            context.MeetingFeedbacks.Add(new MeetingFeedback { MeetingId = scene.Meeting.MeetingId, UserId = scene.First.UserId, Rating = 1 });

            Assert.Equal(PostgresErrorCodes.UniqueViolation, await SqlStateOfAsync(() => context.SaveChangesAsync()));
        }

        [PostgresFact]
        public async Task Enums_AreStoredAsReadableText()
        {
            await using var context = _database.NewContext();
            var staff = NewUser();
            staff.Role = UserRole.Staff;
            context.Users.Add(staff);
            await context.SaveChangesAsync();

            var stored = await context.Database
                .SqlQuery<string>($"SELECT role AS \"Value\" FROM users WHERE user_id = {staff.UserId}")
                .SingleAsync();

            Assert.Equal("Staff", stored);
        }

        [PostgresFact]
        public async Task Dates_AreStoredAsUtc_EvenWhenTheClientSendsNoTimeZone()
        {
            var noTimeZone = DateTimeKind.Unspecified;
            await using var writer = _database.NewContext();
            var scene = await SeedMeetingAsync(writer, new DateTime(2027, 2, 1, 10, 30, 0, noTimeZone));
            writer.Profiles.Add(new Profile { UserId = scene.First.UserId, FullName = "Asha", Gender = "Female", Dob = new DateTime(1996, 4, 12, 0, 0, 0, noTimeZone) });
            await writer.SaveChangesAsync();

            await using var reader = _database.NewContext(); // a fresh context really reads the database
            var meeting = await reader.Meetings.SingleAsync(m => m.MeetingId == scene.Meeting.MeetingId);
            var profile = await reader.Profiles.SingleAsync(p => p.UserId == scene.First.UserId);

            Assert.Equal(new DateTime(2027, 2, 1, 10, 30, 0, DateTimeKind.Utc), meeting.MeetingDate);
            Assert.Equal(DateTimeKind.Utc, meeting.MeetingDate.Kind);
            Assert.Equal(new DateTime(1996, 4, 12, 0, 0, 0, DateTimeKind.Utc), profile.Dob); // a date column: no time of day
        }

        [PostgresFact]
        public async Task Money_IsStoredWithTwoDecimalPlaces()
        {
            await using var context = _database.NewContext();
            var member = NewUser();
            var payment = new Payment { UserId = member.UserId, Amount = 1234.567m };
            context.AddRange(member, payment);
            await context.SaveChangesAsync();

            await using var reader = _database.NewContext();
            Assert.Equal(1234.57m, (await reader.Payments.SingleAsync(p => p.PaymentId == payment.PaymentId)).Amount);
        }

        [PostgresFact]
        public async Task WithMigrateOnStartup_TheAppCreatesTheSchemaOnAnEmptyDatabase()
        {
            var database = PostgresTestServer.NewDatabaseName();
            PostgresTestServer.CreateDatabase(database);
            try
            {
                using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");
                    builder.UseSetting("Jwt:Key", "integration-test-signing-key-0123456789-abcdef");
                    builder.UseSetting("ConnectionStrings:DefaultConnection", PostgresTestServer.ConnectionStringFor(database));
                    builder.UseSetting("Database:MigrateOnStartup", "true");
                });
                using var client = factory.CreateClient(); // starting the host applies the migrations

                var response = await client.GetAsync("/api/membership/packages"); // reads a table that did not exist a moment ago

                Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
            }
            finally
            {
                PostgresTestServer.DropDatabase(database);
            }
        }
    }
}

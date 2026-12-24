using System.Net;
using System.Net.Http.Json;
using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Tests.Support;
using Microsoft.AspNetCore.Mvc;

namespace ArrangeMarriage.Tests.Api
{
    /// <summary>
    /// End to end: a client mistake that only the real database can detect must come back as a clear 4xx, not a 500.
    /// Skipped unless <c>TEST_POSTGRES_CONNECTION</c> is set, because the in-memory provider has no such limits.
    /// </summary>
    public class DatabaseErrorApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public DatabaseErrorApiTests(ApiFactory factory) => _factory = factory;

        [PostgresFact]
        public async Task AValueLongerThanItsColumn_IsA400_AndDoesNotLeakSchemaDetails()
        {
            var member = await _factory.CreateUserAsync();
            await _factory.SeedProfileAsync(member);
            using var client = _factory.ClientFor(member);

            var response = await client.PutAsJsonAsync("/api/profile", new
            {
                userId = member.UserId,
                fullName = "Asha Rao",
                gender = "Female",
                dob = "1996-04-12",
                city = new string('x', 60) // the column holds 50
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>())!;
            Assert.Equal(400, problem.Status);
            Assert.DoesNotContain("character varying", problem.Detail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("city", problem.Detail, StringComparison.OrdinalIgnoreCase);
        }

        [PostgresFact]
        public async Task ARecordPointingAtAMissingUser_IsA409()
        {
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            using var client = _factory.ClientFor(staff);

            var response = await client.PostAsJsonAsync("/api/payment/process",
                new { userId = Guid.NewGuid(), amount = 100m, type = PaymentType.Cash });

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
    }
}

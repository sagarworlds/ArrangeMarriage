using System.Net;
using System.Net.Http.Json;
using ArrangeMarriage.Domain.Entities;

namespace ArrangeMarriage.Tests.Api
{
    /// <summary>A package's feature list is stored as JSON; malformed JSON is the client's mistake and must say so.</summary>
    public class MembershipFeaturesApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public MembershipFeaturesApiTests(ApiFactory factory) => _factory = factory;

        [Fact]
        public async Task CreatePackage_WithValidFeaturesJson_IsAccepted()
        {
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            using var client = _factory.ClientFor(staff);

            var response = await client.PostAsJsonAsync("/api/membership/packages",
                new { name = "Gold", price = 999.5m, durationDays = 30, featuresJson = "{\"chat\":true,\"profiles\":50}" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var created = (await response.Content.ReadFromJsonAsync<MembershipPackage>())!;
            Assert.Contains("\"chat\"", created.FeaturesJson);
        }

        [Theory]
        [InlineData("not json")]
        [InlineData("{\"unterminated\": ")]
        [InlineData("")]
        public async Task CreatePackage_WithMalformedFeaturesJson_Returns400(string featuresJson)
        {
            var staff = await _factory.CreateUserAsync(UserRole.Admin);
            using var client = _factory.ClientFor(staff);

            var response = await client.PostAsJsonAsync("/api/membership/packages",
                new { name = "Broken", price = 10m, durationDays = 30, featuresJson });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreatePackage_WithoutFeatures_IsAccepted()
        {
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            using var client = _factory.ClientFor(staff);

            var response = await client.PostAsJsonAsync("/api/membership/packages", new { name = "Basic", price = 0m, durationDays = 30 });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

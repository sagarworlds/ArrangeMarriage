using System.Net;
using System.Net.Http.Json;
using ArrangeMarriage.API.Dtos;
using ArrangeMarriage.Domain.Entities;

namespace ArrangeMarriage.Tests.Api
{
    public class AdminApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public AdminApiTests(ApiFactory factory) => _factory = factory;

        [Theory]
        [InlineData("/api/admin/overview")]
        [InlineData("/api/admin/users")]
        [InlineData("/api/admin/payments")]
        [InlineData("/api/admin/proposals")]
        [InlineData("/api/admin/meetings")]
        public async Task AdminEndpoints_RequireStaffRole(string path)
        {
            var member = await _factory.CreateUserAsync(UserRole.Bride);
            var admin = await _factory.CreateUserAsync(UserRole.Admin);
            using var anon = _factory.ClientFor(null);
            using var asMember = _factory.ClientFor(member);
            using var asAdmin = _factory.ClientFor(admin);

            Assert.Equal(HttpStatusCode.Unauthorized, (await anon.GetAsync(path)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await asMember.GetAsync(path)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await asAdmin.GetAsync(path)).StatusCode);
        }

        [Fact]
        public async Task GetAllUsers_NeverExposesPasswordHashes()
        {
            await _factory.CreateUserAsync();
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            using var client = _factory.ClientFor(staff);

            var response = await client.GetAsync("/api/admin/users");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain("passwordHash", body, StringComparison.OrdinalIgnoreCase);
            var users = await response.Content.ReadFromJsonAsync<List<UserResponse>>();
            Assert.NotEmpty(users!);
        }

        [Fact]
        public async Task ProfileSections_CanBeReadByOwnerAndStaff_Only()
        {
            var owner = await _factory.CreateUserAsync();
            var stranger = await _factory.CreateUserAsync();
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            var profileId = await _factory.SeedProfileAsync(owner);
            await _factory.SeedFamilyAsync(profileId, "Ramesh Rao");
            await _factory.SeedPreferenceAsync(profileId, "Hindu");

            using var asOwner = _factory.ClientFor(owner);
            using var asStranger = _factory.ClientFor(stranger);
            using var asStaff = _factory.ClientFor(staff);

            var familyOwner = await asOwner.GetFromJsonAsync<FamilyDetail>($"/api/profile/family/{profileId}");
            var prefOwner = await asOwner.GetFromJsonAsync<PartnerPreference>($"/api/profile/preferences/{profileId}");
            Assert.Equal("Ramesh Rao", familyOwner!.FatherName);
            Assert.Equal("Hindu", prefOwner!.PreferredReligion);

            Assert.Equal(HttpStatusCode.Forbidden, (await asStranger.GetAsync($"/api/profile/family/{profileId}")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await asStranger.GetAsync($"/api/profile/preferences/{profileId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await asStaff.GetAsync($"/api/profile/family/{profileId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await asStaff.GetAsync($"/api/profile/preferences/{profileId}")).StatusCode);
        }
    }
}

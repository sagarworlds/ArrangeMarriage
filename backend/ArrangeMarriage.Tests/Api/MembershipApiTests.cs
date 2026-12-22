using System.Net;
using System.Net.Http.Json;
using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Tests.Api
{
    public class MembershipApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public MembershipApiTests(ApiFactory factory) => _factory = factory;

        [Fact]
        public async Task Packages_CanBeCreatedByStaff_AndListedPublicly()
        {
            var member = await _factory.CreateUserAsync();
            var staff = await _factory.CreateUserAsync(UserRole.Admin);
            using var asMember = _factory.ClientFor(member);
            using var asStaff = _factory.ClientFor(staff);
            using var anon = _factory.ClientFor(null);

            var forbidden = await asMember.PostAsJsonAsync("/api/membership/packages", new { name = "MemberHack", price = 0m, durationDays = 30 });
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

            var created = await asStaff.PostAsJsonAsync("/api/membership/packages", new
            {
                name = "Gold",
                description = "Priority matchmaking",
                price = 15000m,
                durationDays = 90
            });
            Assert.Equal(HttpStatusCode.OK, created.StatusCode);

            var list = await anon.GetFromJsonAsync<List<MembershipPackage>>("/api/membership/packages");
            Assert.Contains(list!, p => p.Name == "Gold");
        }

        [Fact]
        public async Task Subscribe_ByMember_AlwaysStartsPending_AndEnforcesOwnership()
        {
            var member = await _factory.CreateUserAsync();
            var stranger = await _factory.CreateUserAsync();
            var staff = await _factory.CreateUserAsync(UserRole.Staff);

            var packageId = await _factory.WithDbAsync(async db =>
            {
                var pkg = new MembershipPackage { Name = "Silver", Price = 5000m, DurationDays = 30 };
                db.MembershipPackages.Add(pkg);
                await db.SaveChangesAsync();
                return pkg.PackageId;
            });

            using var asMember = _factory.ClientFor(member);
            using var asStranger = _factory.ClientFor(stranger);
            using var asStaff = _factory.ClientFor(staff);

            var response = await asMember.PostAsJsonAsync("/api/membership/subscribe", new
            {
                userId = member.UserId,
                packageId,
                paymentStatus = "Paid"
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var sub = (await response.Content.ReadFromJsonAsync<Subscription>())!;
            Assert.Equal("Pending", sub.PaymentStatus);

            Assert.Equal(HttpStatusCode.Forbidden,
                (await asStranger.GetAsync($"/api/membership/subscriptions/{member.UserId}")).StatusCode);

            var mine = await asMember.GetFromJsonAsync<List<Subscription>>($"/api/membership/subscriptions/{member.UserId}");
            Assert.Single(mine!);

            var activate = await asStaff.PutAsJsonAsync($"/api/membership/subscriptions/{sub.SubscriptionId}/status", new { paymentStatus = "Paid" });
            Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
            var updated = await _factory.WithDbAsync(db => db.Subscriptions.AsNoTracking().SingleAsync(s => s.SubscriptionId == sub.SubscriptionId));
            Assert.Equal("Paid", updated.PaymentStatus);
        }
    }
}

using System.Net;
using System.Net.Http.Json;
using ArrangeMarriage.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Tests.Api
{
    public class DocumentApiTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public DocumentApiTests(ApiFactory factory) => _factory = factory;

        [Fact]
        public async Task UploadDocument_StartsUnverified_WithServerAssignedId_AndIsReadableByOwner()
        {
            var member = await _factory.CreateUserAsync();
            using var client = _factory.ClientFor(member);

            var response = await client.PostAsJsonAsync("/api/document", new
            {
                documentId = Guid.NewGuid(),
                userId = member.UserId,
                documentType = "Aadhaar",
                fileUrl = "https://example.com/docs/aadhaar.pdf",
                isVerified = true
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var created = (await response.Content.ReadFromJsonAsync<Document>())!;
            Assert.False(created.IsVerified);
            Assert.Null(created.VerifiedAt);

            var mine = await client.GetFromJsonAsync<List<Document>>($"/api/document/user/{member.UserId}");
            Assert.Single(mine!);
            Assert.Equal(created.DocumentId, mine![0].DocumentId);
        }

        [Fact]
        public async Task UploadAndListDocuments_ForAnotherUser_IsForbidden()
        {
            var owner = await _factory.CreateUserAsync();
            var stranger = await _factory.CreateUserAsync();
            using var asStranger = _factory.ClientFor(stranger);

            var post = await asStranger.PostAsJsonAsync("/api/document", new
            {
                userId = owner.UserId,
                documentType = "PAN",
                fileUrl = "https://example.com/pan.pdf"
            });
            var get = await asStranger.GetAsync($"/api/document/user/{owner.UserId}");

            Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, get.StatusCode);
        }

        [Fact]
        public async Task VerifyDocument_RequiresStaff_AndMarksDocumentVerified()
        {
            var owner = await _factory.CreateUserAsync();
            var staff = await _factory.CreateUserAsync(UserRole.Staff);
            using var asOwner = _factory.ClientFor(owner);
            using var asStaff = _factory.ClientFor(staff);

            var upload = await asOwner.PostAsJsonAsync("/api/document", new
            {
                userId = owner.UserId,
                documentType = "Passport",
                fileUrl = "https://example.com/passport.pdf"
            });
            var doc = (await upload.Content.ReadFromJsonAsync<Document>())!;

            Assert.Equal(HttpStatusCode.Forbidden, (await asOwner.GetAsync("/api/document/pending")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await asOwner.PutAsync($"/api/document/verify/{doc.DocumentId}", null)).StatusCode);

            var pending = await asStaff.GetFromJsonAsync<List<Document>>("/api/document/pending");
            Assert.Contains(pending!, d => d.DocumentId == doc.DocumentId);

            var verify = await asStaff.PutAsync($"/api/document/verify/{doc.DocumentId}", null);
            Assert.Equal(HttpStatusCode.OK, verify.StatusCode);

            var stored = await _factory.WithDbAsync(db => db.Documents.AsNoTracking().SingleAsync(d => d.DocumentId == doc.DocumentId));
            Assert.True(stored.IsVerified);
            Assert.NotNull(stored.VerifiedAt);
        }
    }
}

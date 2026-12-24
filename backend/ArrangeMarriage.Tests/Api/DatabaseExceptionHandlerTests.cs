using System.Text.Json;
using ArrangeMarriage.API.ErrorHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace ArrangeMarriage.Tests.Api
{
    /// <summary>How PostgreSQL constraint violations are answered. Pure unit tests: no database involved.</summary>
    public class DatabaseExceptionHandlerTests
    {
        private readonly DatabaseExceptionHandler _handler = new(NullLogger<DatabaseExceptionHandler>.Instance);

        private static DbUpdateException DatabaseRejected(string sqlState, string message = "details the client must not see") =>
            new("save failed", new PostgresException(message, "ERROR", "ERROR", sqlState, constraintName: "ix_secret_schema_name"));

        private async Task<(bool Handled, int Status, string Body)> HandleAsync(Exception exception)
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var handled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            context.Response.Body.Position = 0;
            return (handled, context.Response.StatusCode, await new StreamReader(context.Response.Body).ReadToEndAsync());
        }

        [Theory]
        [InlineData(PostgresErrorCodes.UniqueViolation, 409)]
        [InlineData(PostgresErrorCodes.ForeignKeyViolation, 409)]
        [InlineData(PostgresErrorCodes.StringDataRightTruncation, 400)]
        [InlineData(PostgresErrorCodes.CheckViolation, 400)]
        [InlineData(PostgresErrorCodes.NotNullViolation, 400)]
        [InlineData(PostgresErrorCodes.NumericValueOutOfRange, 400)]
        [InlineData(PostgresErrorCodes.InvalidTextRepresentation, 400)]
        public async Task ClientMistakes_AreAnsweredWithTheRightStatus(string sqlState, int expectedStatus)
        {
            var (handled, status, body) = await HandleAsync(DatabaseRejected(sqlState));

            Assert.True(handled);
            Assert.Equal(expectedStatus, status);
            Assert.Equal(expectedStatus, JsonDocument.Parse(body).RootElement.GetProperty("status").GetInt32());
        }

        [Fact]
        public async Task TheResponse_NeverEchoesDatabaseDetails()
        {
            var (_, _, body) = await HandleAsync(DatabaseRejected(PostgresErrorCodes.UniqueViolation, "Key (email)=(a@b.c) already exists"));

            Assert.DoesNotContain("a@b.c", body);
            Assert.DoesNotContain("ix_secret_schema_name", body);
            Assert.DoesNotContain("email", body, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(PostgresErrorCodes.DeadlockDetected)]
        [InlineData(PostgresErrorCodes.UndefinedTable)]
        public async Task OtherDatabaseErrors_AreLeftToTheDefaultHandler(string sqlState)
        {
            var (handled, _, _) = await HandleAsync(DatabaseRejected(sqlState));

            Assert.False(handled); // a genuine fault: it should stay a visible 500
        }

        [Fact]
        public async Task NonDatabaseExceptions_AreNotHandled()
        {
            Assert.False((await HandleAsync(new InvalidOperationException("boom"))).Handled);
            Assert.False((await HandleAsync(new DbUpdateException("no inner exception"))).Handled);
        }
    }
}

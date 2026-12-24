using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace ArrangeMarriage.API.ErrorHandling
{
    /// <summary>
    /// Turns PostgreSQL constraint violations into the HTTP answer the client deserves. The in-memory test provider
    /// enforces none of these, so without this a too-long city name, or two people registering the same username at the
    /// same moment, would surface as an opaque 500.
    /// <para>
    /// Only well-understood client mistakes are mapped; anything else is left to the default handler (a 500), because
    /// that is a bug worth seeing. The response never echoes database messages, which can reveal schema details.
    /// </para>
    /// </summary>
    public sealed class DatabaseExceptionHandler : IExceptionHandler
    {
        private sealed record Mapping(int Status, string Title, string Detail);

        // PostgreSQL SQLSTATE codes: https://www.postgresql.org/docs/current/errcodes-appendix.html
        private static readonly IReadOnlyDictionary<string, Mapping> Mappings = new Dictionary<string, Mapping>
        {
            [PostgresErrorCodes.UniqueViolation] = new(StatusCodes.Status409Conflict, "Conflict",
                "A record with the same unique value already exists."),
            [PostgresErrorCodes.ForeignKeyViolation] = new(StatusCodes.Status409Conflict, "Conflict",
                "The request refers to a record that does not exist, or one that is still in use."),
            [PostgresErrorCodes.StringDataRightTruncation] = new(StatusCodes.Status400BadRequest, "Bad Request",
                "A value is longer than allowed."),
            [PostgresErrorCodes.CheckViolation] = new(StatusCodes.Status400BadRequest, "Bad Request",
                "A value is outside the allowed range."),
            [PostgresErrorCodes.NotNullViolation] = new(StatusCodes.Status400BadRequest, "Bad Request",
                "A required value is missing."),
            [PostgresErrorCodes.NumericValueOutOfRange] = new(StatusCodes.Status400BadRequest, "Bad Request",
                "A number is outside the allowed range."),
            [PostgresErrorCodes.InvalidTextRepresentation] = new(StatusCodes.Status400BadRequest, "Bad Request",
                "A value is not in a valid format.")
        };

        private readonly ILogger<DatabaseExceptionHandler> _logger;

        public DatabaseExceptionHandler(ILogger<DatabaseExceptionHandler> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc />
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not DbUpdateException { InnerException: PostgresException postgres }
                || !Mappings.TryGetValue(postgres.SqlState, out var mapping))
            {
                return false;
            }

            // The details developers need go to the log; the client gets only the generic explanation.
            _logger.LogWarning(exception,
                "Request rejected by the database: {SqlState} on table {Table}, constraint {Constraint}",
                postgres.SqlState, postgres.TableName, postgres.ConstraintName);

            httpContext.Response.StatusCode = mapping.Status;
            await httpContext.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = mapping.Status, Title = mapping.Title, Detail = mapping.Detail },
                cancellationToken);
            return true;
        }
    }
}

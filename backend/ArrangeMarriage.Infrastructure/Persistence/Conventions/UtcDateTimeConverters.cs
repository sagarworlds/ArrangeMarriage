using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ArrangeMarriage.Infrastructure.Persistence.Conventions
{
    /// <summary>
    /// Every instant in this application is UTC. Npgsql refuses to write a <c>DateTime</c> whose Kind is
    /// <see cref="DateTimeKind.Unspecified"/> to a <c>timestamptz</c> column (a client sending "2027-02-01T10:00:00"
    /// would otherwise get a server error), so values are normalised to UTC on the way in and labelled UTC on the way out.
    /// </summary>
    internal static class UtcDateTime
    {
        internal static DateTime ToUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

        internal static DateTime MarkUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    /// <summary>Normalises <see cref="DateTime"/> properties to UTC.</summary>
    public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(value => UtcDateTime.ToUtc(value), value => UtcDateTime.MarkUtc(value))
        {
        }
    }

    /// <summary>Normalises nullable <see cref="DateTime"/> properties to UTC.</summary>
    public sealed class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
    {
        public NullableUtcDateTimeConverter()
            : base(
                value => value.HasValue ? UtcDateTime.ToUtc(value.Value) : value,
                value => value.HasValue ? UtcDateTime.MarkUtc(value.Value) : value)
        {
        }
    }
}

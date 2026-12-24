using ArrangeMarriage.Infrastructure.Persistence.Conventions;

namespace ArrangeMarriage.Tests.Persistence
{
    /// <summary>All stored instants are UTC, whatever Kind a client's date arrives with.</summary>
    public class UtcDateTimeConverterTests
    {
        private static readonly UtcDateTimeConverter Converter = new();
        private static readonly NullableUtcDateTimeConverter NullableConverter = new();

        private static DateTime ToProvider(DateTime value) => (DateTime)Converter.ConvertToProvider(value)!;
        private static DateTime FromProvider(DateTime value) => (DateTime)Converter.ConvertFromProvider(value)!;

        [Fact]
        public void AnUnspecifiedKind_IsTreatedAsUtc_WithTheSameClockTime()
        {
            var unspecified = new DateTime(2027, 2, 1, 10, 30, 0, DateTimeKind.Unspecified);

            var stored = ToProvider(unspecified);

            Assert.Equal(DateTimeKind.Utc, stored.Kind);
            Assert.Equal(unspecified.Ticks, stored.Ticks);
        }

        [Fact]
        public void ALocalKind_IsConvertedToTheSameInstantInUtc()
        {
            var local = new DateTime(2027, 2, 1, 10, 30, 0, DateTimeKind.Local);

            var stored = ToProvider(local);

            Assert.Equal(DateTimeKind.Utc, stored.Kind);
            Assert.Equal(local.ToUniversalTime(), stored);
        }

        [Fact]
        public void AUtcKind_IsLeftUntouched()
        {
            var utc = new DateTime(2027, 2, 1, 10, 30, 0, DateTimeKind.Utc);

            Assert.Equal(utc, ToProvider(utc));
        }

        [Fact]
        public void ValuesReadBack_AreLabelledUtc()
        {
            var fromDatabase = new DateTime(2027, 2, 1, 10, 30, 0, DateTimeKind.Unspecified);

            Assert.Equal(DateTimeKind.Utc, FromProvider(fromDatabase).Kind);
        }

        [Fact]
        public void NullableValues_KeepNull_AndNormaliseWhenPresent()
        {
            Assert.Null(NullableConverter.ConvertToProvider(null));
            Assert.Null(NullableConverter.ConvertFromProvider(null));

            var stored = (DateTime?)NullableConverter.ConvertToProvider((DateTime?)new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Unspecified));
            Assert.Equal(DateTimeKind.Utc, stored!.Value.Kind);
        }
    }
}

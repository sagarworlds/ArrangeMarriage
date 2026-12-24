using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Infrastructure.Persistence
{
    /// <summary>
    /// The one place that says how the application talks to PostgreSQL. The web app and the design-time factory
    /// (used by <c>dotnet ef</c>) both call it, so migrations are always generated from the same configuration
    /// the application runs with.
    /// </summary>
    public static class PersistenceConfiguration
    {
        /// <summary>
        /// Configures PostgreSQL with snake_case table and column names (<c>users</c>, <c>user_id</c>), the
        /// convention PostgreSQL tooling and hand-written SQL expect.
        /// </summary>
        /// <param name="options">The options being built.</param>
        /// <param name="connectionString">PostgreSQL connection string.</param>
        public static DbContextOptionsBuilder UseApplicationDatabase(this DbContextOptionsBuilder options, string? connectionString)
        {
            return options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention();
        }
    }
}

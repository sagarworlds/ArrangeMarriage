using ArrangeMarriage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ArrangeMarriage.Tests.Persistence
{
    /// <summary>
    /// Guards that the model, the migrations and the documented SQL cannot drift apart. They need no database:
    /// the context is configured exactly like the application's but never connects.
    /// </summary>
    public class ModelAndSchemaTests
    {
        private static ApplicationDbContext NewContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>();
            options.UseApplicationDatabase("Host=localhost;Database=never_connected");
            return new ApplicationDbContext(options.Options);
        }

        [Fact]
        public void EveryModelChange_HasAMigration()
        {
            using var context = NewContext();

            Assert.False(
                context.Database.HasPendingModelChanges(),
                "The model changed but no migration captures it. Add one (see 'Database migrations' in the README), " +
                "then run scripts/generate-schema-sql.sh.");
        }

        [Fact]
        public void DocsSchemaSql_IsExactlyWhatTheMigrationsGenerate()
        {
            using var context = NewContext();
            var generated = context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
            var documented = File.ReadAllText(FindFromRepositoryRoot("docs", "database_schema.sql"));

            // The file is the generated script under a header comment. Line endings may differ between checkouts.
            Assert.True(
                Normalize(documented).EndsWith(Normalize(generated), StringComparison.Ordinal),
                "docs/database_schema.sql is out of date. Regenerate it with scripts/generate-schema-sql.sh and commit the result.");
        }

        [Fact]
        public void TheSchemaUsesSnakeCaseNames()
        {
            using var context = NewContext();

            var tables = context.Model.GetEntityTypes().Select(e => e.GetTableName()).ToList();

            Assert.Contains("users", tables);
            Assert.Contains("family_details", tables);
            Assert.Contains("meeting_feedback", tables);
            Assert.All(tables, name => Assert.Matches("^[a-z_]+$", name!));
        }

        private static string Normalize(string text) => text.Replace("\r\n", "\n").TrimEnd();

        private static string FindFromRepositoryRoot(params string[] relativePath)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var candidate = Path.Combine(new[] { directory.FullName }.Concat(relativePath).ToArray());
                if (File.Exists(candidate)) return candidate;
                directory = directory.Parent;
            }

            throw new FileNotFoundException($"Could not find {Path.Combine(relativePath)} above {AppContext.BaseDirectory}.");
        }
    }
}

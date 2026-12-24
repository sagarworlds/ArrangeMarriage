using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ArrangeMarriage.Infrastructure.Persistence
{
    /// <summary>
    /// Lets <c>dotnet ef</c> create the context without starting the web application, so generating a migration needs
    /// neither the app's secrets nor a running database. To apply migrations to a real database, set
    /// <c>ConnectionStrings__DefaultConnection</c> (or pass <c>--connection</c> to <c>dotnet ef database update</c>).
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        private const string ConnectionStringVariable = "ConnectionStrings__DefaultConnection";
        private const string DesignTimeOnlyConnection = "Host=localhost;Database=arrange_marriage_design_time";

        /// <inheritdoc />
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DesignTimeOnlyConnection;

            var options = new DbContextOptionsBuilder<ApplicationDbContext>();
            options.UseApplicationDatabase(connectionString);

            return new ApplicationDbContext(options.Options);
        }
    }
}

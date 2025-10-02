using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Session001.Data
{
    // Ensures EF Core Tools can create the DbContext at design-time (Update-Database, Add-Migration, etc.)
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Resolve configuration from multiple common locations
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
            var basePath = Directory.GetCurrentDirectory();

            var configurationBuilder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
                // Also try the API project's appsettings since connection strings usually live there
                .AddJsonFile(Path.Combine("..", "Session001.API", "appsettings.json"), optional: true, reloadOnChange: false)
                .AddJsonFile(Path.Combine("..", "Session001.API", $"appsettings.{environment}.json"), optional: true, reloadOnChange: false)
                // Environment variables override JSON (e.g., ConnectionStrings__DefaultConnection)
                .AddEnvironmentVariables();

            var configuration = configurationBuilder.Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "No connection string named 'DefaultConnection' was found. Provide it via appsettings.json or the 'ConnectionStrings__DefaultConnection' environment variable.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}

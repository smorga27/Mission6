using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mission6.Data
{
    // Allows 'dotnet-aspnet-codegenerator' and 'dotnet ef' to create MovieContext at design-time
    public class DesignTimeMovieContextFactory : IDesignTimeDbContextFactory<MovieContext>
    {
        public MovieContext CreateDbContext(string[] args)
        {
            // Build configuration from appsettings.json (same directory as the .csproj at runtime)
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            var connectionString = configuration.GetConnectionString("MoviesConnection");

            var optionsBuilder = new DbContextOptionsBuilder<MovieContext>();
            optionsBuilder.UseSqlite(connectionString);

            return new MovieContext(optionsBuilder.Options);
        }
    }
}
``

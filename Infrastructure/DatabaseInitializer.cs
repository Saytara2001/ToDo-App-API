using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure
{
    public class DatabaseInitializer
    {
        private readonly ILogger<DatabaseInitializer> _logger;
        private readonly IServiceProvider _serviceProvider;

        public DatabaseInitializer(IServiceProvider serviceProvider, ILogger<DatabaseInitializer> logger)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }
        public async Task InitializeDatabaseAsync()
        {
            _logger.LogInformation("Starting Database Initialization");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                bool dbExists = await dbContext.Database.CanConnectAsync();

                if (!dbExists)
                {
                    _logger.LogInformation("Database doesn't Exist. Creating Database and Applying Migrations");
                    await dbContext.Database.MigrateAsync();
                    _logger.LogInformation("Database Created and Migrations Applied Successfully");
                }
                else
                {
                    var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
                    var pendingMigrationsList = pendingMigrations.ToList();

                    if (pendingMigrationsList.Any())
                    {
                        _logger.LogInformation("Pending Migrations Found: {Migrations}", string.Join(", ", pendingMigrationsList));
                        await dbContext.Database.MigrateAsync();
                    }
                    else
                    {
                        _logger.LogInformation("Database is Up-To-Date. No Migrations Applied");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An Error Occurred During Database Initialization");
                throw;
            }
        }
    }
}

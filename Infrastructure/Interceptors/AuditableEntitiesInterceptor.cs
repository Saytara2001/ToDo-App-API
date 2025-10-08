using Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Interceptors
{
    public class AuditableEntitiesInterceptor : SaveChangesInterceptor
    {
        private readonly ILogger<AuditableEntitiesInterceptor> _logger;

        public AuditableEntitiesInterceptor(ILogger<AuditableEntitiesInterceptor> logger)
        {
            _logger = logger;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            return HandleChangesAsync(eventData, result, cancellationToken);
        }

        private async ValueTask<InterceptionResult<int>> HandleChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken)
        {
            await Task.Delay(0);

            var dbContext = eventData.Context;
            if (dbContext is null)
            {
                _logger.LogWarning("DbContext is null during saving changes.");
                return result;
            }

            var entries = dbContext.ChangeTracker
                                    .Entries<IAuditableEntity>()
                                    .Where(e => e.State is EntityState.Added || e.State is EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State is EntityState.Added)
                {
                    entityEntry.Property(e => e.CreatedOnUtc).CurrentValue = DateTime.UtcNow;
                }
                else if (entityEntry.State is EntityState.Modified)
                {
                    if (HasModifiedProperties(entityEntry))
                        entityEntry.Property(e => e.ModifiedOnUtc).CurrentValue = DateTime.UtcNow;
                }
            }

            return result;
        }

        private bool HasModifiedProperties(EntityEntry<IAuditableEntity> entity)
        {
            return entity.Properties.Any(e => e.IsModified && e.Metadata.Name != nameof(IAuditableEntity.CreatedOnUtc));
        }
    }
}

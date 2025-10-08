using Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Interceptors
{
    public class DeleteEntitiesInterceptor : SaveChangesInterceptor
    {
        private readonly ILogger<DeleteEntitiesInterceptor> _logger;

        public DeleteEntitiesInterceptor(ILogger<DeleteEntitiesInterceptor> logger)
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

        private async ValueTask<InterceptionResult<int>> HandleChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            await Task.Delay(0);
            var dbContext = eventData.Context;
            if (dbContext is null)
            {
                _logger.LogWarning("DbContext is null during saving changes.");
                return result;
            }

            var entries = dbContext.ChangeTracker
                                    .Entries<IDeleteEntities>()
                                    .Where(e => e.State is EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Modified)
                {
                    if (entityEntry.Property(nameof(IDeleteEntities.ForceDelete)).IsModified == true)
                    {
                        HandleHardDelete(entityEntry);
                    }
                    if (entityEntry.Property(nameof(IDeleteEntities.IsDeleted)).IsModified == true)
                    {
                        if ((bool)entityEntry.Property(nameof(IDeleteEntities.IsDeleted)).CurrentValue!)
                            HandleSoftDelete(entityEntry);
                        else
                            entityEntry.Property(nameof(IDeleteEntities.RestoredAtUtc)).CurrentValue = DateTime.UtcNow;
                    }
                }
            }
            return result;
        }

        private void HandleHardDelete(EntityEntry<IDeleteEntities> entityEntry)
        {
            entityEntry.State = EntityState.Deleted;

            HandleOwnedNavigation(entityEntry);
        }

        private void HandleSoftDelete(EntityEntry<IDeleteEntities> entityEntry)
        {
            entityEntry.Property(nameof(IDeleteEntities.DeletedAtUtc)).CurrentValue = DateTime.UtcNow;

            HandleOwnedNavigation(entityEntry);
        }

        private void HandleOwnedNavigation(EntityEntry<IDeleteEntities> entityEntry)
        {
            var ownedNavigations = entityEntry.Metadata
                .GetNavigations()
                .Where(e => e.IsEagerLoaded);

            foreach (var ownedNavigation in ownedNavigations)
            {
                var ownedEntry = entityEntry.Reference(ownedNavigation.Name);
                if (ownedEntry?.TargetEntry?.State == EntityState.Deleted)
                {
                    ownedEntry.TargetEntry.State = EntityState.Unchanged;
                }
            }
        }
    }
}

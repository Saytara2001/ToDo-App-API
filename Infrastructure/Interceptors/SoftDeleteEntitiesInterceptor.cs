using Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;

namespace Infrastructure.Interceptors
{
    public class SoftDeleteEntitiesInterceptor : SaveChangesInterceptor
    {
        private readonly ILogger<SoftDeleteEntitiesInterceptor> _logger;

        public SoftDeleteEntitiesInterceptor(ILogger<SoftDeleteEntitiesInterceptor> logger)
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
                                    .Entries<ISoftDeleteEntity>()
                                    .Where(e => e.State == EntityState.Deleted || e.Property(e => e.IsDeleted).IsModified);

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Deleted)
                {
                    HandleSoftDelete(entityEntry);
                }
                else if (entityEntry.State == EntityState.Modified && entityEntry.Property(e => e.IsDeleted).IsModified)
                {
                    if (entityEntry.Property(e => e.IsDeleted).CurrentValue is false)
                        entityEntry.Property(e => e.RestoredAtUtc).CurrentValue = DateTime.UtcNow;
                }
            }
            return result;
        }

        private void HandleSoftDelete(EntityEntry<ISoftDeleteEntity> entityEntry)
        {
            entityEntry.State = EntityState.Modified;
            entityEntry.Property(e => e.IsDeleted).CurrentValue = true;
            entityEntry.Property(nameof(ISoftDeleteEntity.DeletedAtUtc)).CurrentValue = DateTime.UtcNow;

            HandleOwnedNavigation(entityEntry);
        }

        private void HandleOwnedNavigation(EntityEntry<ISoftDeleteEntity> entityEntry)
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

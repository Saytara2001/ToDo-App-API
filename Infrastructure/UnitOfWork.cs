using Domain.Repositories;
using Infrastructure.Repositories;
using System.Collections;

namespace Infrastructure
{
    public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
    {
        private Hashtable _repositories;

        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
            => await context.SaveChangesAsync(cancellationToken);

        public void Dispose()
            => context.Dispose();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories is null)
                _repositories = new Hashtable();

            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repo = new GenericRepository<TEntity>(context);
                _repositories.Add(type, repo);
            }

            return (IGenericRepository<TEntity>)_repositories[type]!;
        }
    }
}

using Domain.Repositories;
using Domain.Specification;
using Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly DbSet<TEntity> _entity;
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _entity = context.Set<TEntity>();
        }

        public bool HasData()
            => _entity.Any();

        public IQueryable<TEntity> GetQueryable()
            => _entity;

        public async Task<IReadOnlyList<TEntity>> GetAllAsync()
           => await _entity.AsNoTracking().ToListAsync();

        public async Task<(IQueryable<TEntity> data, int count)> GetWithSpecAsync(
            Specification<TEntity> specifications, CancellationToken cancellationToken = default)
        {
            return await SpecificationEvaluator<TEntity>.GetQueryAsync(_entity, specifications, cancellationToken);
        }

        public async Task<TEntity?> GetEntityWithSpecAsync(
            Specification<TEntity> specifications, CancellationToken cancellationToken = default)
        {
            var (query, _) = await GetWithSpecAsync(specifications, cancellationToken);
            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await _entity.AddAsync(entity, cancellationToken);

        public async Task AddRangeAsync(List<TEntity> entities, CancellationToken cancellationToken = default)
            => await _entity.AddRangeAsync(entities, cancellationToken);

        public async Task<TEntity?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
            => await _entity.FindAsync(id, cancellationToken);

        public void Update(TEntity entity)
            => _entity.Update(entity);

        public void UpdateRange(IEnumerable<TEntity> entities)
            => _entity.UpdateRange(entities);

        public void Delete(TEntity entity)
            => _entity.Remove(entity);

        public void DeleteRange(IEnumerable<TEntity> entities)
            => _entity.RemoveRange(entities);

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken) > 0;

    }
}

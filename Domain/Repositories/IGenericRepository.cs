using Domain.Specification;

namespace Domain.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        bool HasData();

        #region Get
        IQueryable<TEntity> GetQueryable();
        Task<IReadOnlyList<TEntity>> GetAllAsync(); 
        Task<TEntity?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default);
        Task<(IQueryable<TEntity> data, int count)> GetWithSpecAsync(Specification<TEntity> specifications, CancellationToken cancellationToken = default);
        Task<TEntity?> GetEntityWithSpecAsync(Specification<TEntity> specifications, CancellationToken cancellationToken = default);
        #endregion

        #region Add
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task AddRangeAsync(List<TEntity> entities, CancellationToken cancellationToken = default);
        #endregion

        #region Update
        void Update(TEntity entity);
        void UpdateRange(IEnumerable<TEntity> entities);
        #endregion

        #region Delete
        void Delete(TEntity entity);
        void DeleteRange(IEnumerable<TEntity> entities); 
        #endregion

        Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default); 
    }
}

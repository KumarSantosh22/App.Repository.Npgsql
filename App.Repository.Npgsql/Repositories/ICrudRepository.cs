namespace App.Repository.Npgsql.Repositories
{
    /// <summary>
    /// Provides basic CRUD operations for a specific entity type.
    /// </summary>
    public interface ICrudRepository<T, TKey> where T : class
    {
        /// <summary>
        /// Adds a single entity to the data store.
        /// </summary>
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds multiple entities to the data store.
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing entity in the data store.
        /// </summary>
        Task<T> UpdateAsync(TKey key, T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates multiple entities in the data store.
        /// </summary>
        void UpdateRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes an entity from the data store.
        /// </summary>
        T Delete(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes an entity by its identifier.
        /// </summary>
        Task<T?> RemoveAsync(TKey id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes multiple entities.
        /// </summary>
        void RemoveRange(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists all changes to the data store.
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a single entity by its identifier.
        /// </summary>
        Task<T> GetAsync(TKey id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all entities from the data store.
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}

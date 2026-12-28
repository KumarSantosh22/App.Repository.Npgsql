using System.Linq.Expressions;

namespace App.Repository.Npgsql.Repositories
{
    /// <summary>
    /// Provides querying capabilities for filtering and retrieval.
    /// </summary>
    public interface IQueryableRepository<T> where T : class
    {
        /// <summary>
        /// Returns an <see cref="IQueryable{T}"/> for the entity type.
        /// </summary>
        IQueryable<T> Queryable(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a filtered <see cref="IQueryable{T}"/> based on a predicate.
        /// </summary>
        IQueryable<T> Queryable(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds the first entity that matches the given predicate, or null.
        /// </summary>
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds a single entity that matches the predicate, or null.
        /// Throws if more than one match exists.
        /// </summary>
        Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all entities matching the predicate.
        /// </summary>
        Task<IEnumerable<T>> WhereAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

        /// <summary>
        /// Counts the number of entities matching the predicate.
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
    }
}

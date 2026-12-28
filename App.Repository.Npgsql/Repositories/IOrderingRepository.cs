using System.Linq.Expressions;

namespace App.Repository.Npgsql.Repositories
{
    /// <summary>
    /// Provides ordered retrieval of entities.
    /// </summary>
    public interface IOrderingRepository<T, TKey> where T : class
    {
        /// <summary>
        /// Retrieves entities matching the predicate, ordered ascending by the key.
        /// </summary>
        Task<IEnumerable<T>> FetchAndOrderByAscendingAsync(
            Expression<Func<T, bool>> expression,
            Expression<Func<T, TKey>> orderByExpression, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves entities matching the predicate, ordered descending by the key.
        /// </summary>
        Task<IEnumerable<T>> FetchAndOrderByDescendingAsync(
            Expression<Func<T, bool>> expression,
            Expression<Func<T, TKey>> orderByExpression, CancellationToken cancellationToken = default);
    }
}

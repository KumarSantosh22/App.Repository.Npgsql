using System.Linq.Expressions;

namespace App.Repository.Npgsql.Repositories
{

    /// <summary>
    /// Composite repository interface including CRUD, querying, ordering, and SQL command execution.
    /// </summary>
    public interface IRepository<T, TKey> :
        ICrudRepository<T, TKey>,
        IQueryableRepository<T>,
        IOrderingRepository<T, TKey>,
        ISqlCommandRepository<T>
        where T : class
    {
        /// <summary>
        /// Check if any instance is already in DB
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<bool> AnyExistsAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken=default);
    }

    

    
}
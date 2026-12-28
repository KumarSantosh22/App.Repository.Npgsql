using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;


namespace App.Repository.Npgsql.Repositories
{
    /// <summary>
    /// Base abstract repository implementation that provides common data access operations
    /// for entities using Entity Framework Core.
    /// </summary>
    /// <typeparam name="T">Entity type.</typeparam>
    /// <typeparam name="TKey">Type of the entity's primary key.</typeparam>
    public abstract class Repository<T, TKey> : IRepository<T, TKey> where T : class
    {
        protected readonly AppDbContext context;
        private static readonly bool IsSoftDeletable = typeof(ISoftDeletable).IsAssignableFrom(typeof(T));

        /// <summary>
        /// Initializes a new instance of the <see cref="Repository{T, TKey}"/> class.
        /// </summary>
        /// <param name="context">The application DbContext instance.</param>
        protected Repository(AppDbContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context), "DbContext can't be null.");
        }

        #region Create, Read, Update, Delete

        /// <inheritdoc />
        public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            EntityEntry<T> result = await context.Set<T>().AddAsync(entity, cancellationToken);
            return result.Entity;
        }

        /// <inheritdoc />
        public virtual async Task<T> GetAsync(TKey id, CancellationToken cancellationToken = default)
        {
            return await context.Set<T>().FindAsync(id, cancellationToken) ?? throw new InvalidOperationException("Entity not found.");
        }

        /// <inheritdoc />
        public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await context.Set<T>().ToListAsync(cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task<T> UpdateAsync(TKey key, T entity, CancellationToken cancellationToken = default)
        {
            var existing = await context.Set<T>().FindAsync(key, cancellationToken);
            if (existing != null)
            {
                context.Entry(existing).CurrentValues.SetValues(entity);
                return existing;
            }

            EntityEntry<T> result = context.Set<T>().Update(entity);
            return result.Entity;
        }

        /// <inheritdoc />
        public virtual T Delete(T entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            EntityEntry<T> result = context.Set<T>().Remove(entity);
            return result.Entity;
        }

        /// <inheritdoc />
        public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            await context.Set<T>().AddRangeAsync(entities, cancellationToken);
        }

        /// <inheritdoc />
        public void RemoveRange(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            context.Set<T>().RemoveRange(entities);
        }

        /// <inheritdoc />
        public void UpdateRange(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            context.Set<T>().UpdateRange(entities);
        }

        /// <inheritdoc />
        public virtual async Task<T?> RemoveAsync(TKey id, CancellationToken cancellationToken = default)
        {
            T? entityToDelete = await context.Set<T>().FindAsync(id, cancellationToken);
            if (entityToDelete != null)
            {
                context.Set<T>().Remove(entityToDelete);
            }
            return entityToDelete;
        }

        #endregion

        #region Search & Filter

        /// <inheritdoc />
        public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(expression);
            return await context.Set<T>().SingleOrDefaultAsync(expression, cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(expression);
            return await context.Set<T>().FirstOrDefaultAsync(expression, cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task<IEnumerable<T>> WhereAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(expression);
            return await context.Set<T>().Where(expression).ToListAsync(cancellationToken);
        }

        #endregion

        #region Count

        /// <inheritdoc />
        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(expression);
            return await context.Set<T>().CountAsync(expression, cancellationToken);
        }

        #endregion

        #region IQueryable

        /// <inheritdoc />
        public IQueryable<T> Queryable(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return context.Set<T>().AsQueryable();
        }

        /// <inheritdoc />
        public IQueryable<T> Queryable(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(expression);
            return context.Set<T>().Where(expression);
        }

        /// <inheritdoc />
        public IQueryable<T> ExecuteSQLCommand(FormattableString query, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(query);
            return context.Set<T>().FromSql(query);
        }

        #endregion

        #region OrderBy

        /// <inheritdoc />
        public async Task<IEnumerable<T>> FetchAndOrderByAscendingAsync(
            Expression<Func<T, bool>> expression,
            Expression<Func<T, TKey>> orderByExpression,
            CancellationToken cancellationToken = default)
        {
            return await context.Set<T>()
                .Where(expression)
                .OrderBy(orderByExpression)
                .ToListAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<T>> FetchAndOrderByDescendingAsync(
            Expression<Func<T, bool>> expression,
            Expression<Func<T, TKey>> orderByExpression,
            CancellationToken cancellationToken = default)
        {
            return await context.Set<T>()
                .Where(expression)
                .OrderByDescending(orderByExpression)
                .ToListAsync(cancellationToken);
        }

        #endregion

        #region Others
        /// <inheritdoc />
        public async Task<bool> AnyExistsAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
        {
            return await context.Set<T>().AnyAsync(expression,cancellationToken);
        }
        #endregion
    }
}

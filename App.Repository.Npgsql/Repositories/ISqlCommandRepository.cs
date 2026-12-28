namespace App.Repository.Npgsql.Repositories
{
    /// <summary>
    /// Provides ability to execute raw SQL queries.
    /// </summary>
    public interface ISqlCommandRepository<T> where T : class
    {
        /// <summary>
        /// Executes a raw SQL query and returns a queryable result.
        /// </summary>
        IQueryable<T> ExecuteSQLCommand(FormattableString query, CancellationToken cancellationToken = default);
    }
}

// <copyright file="IDbHelper.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using Ms_bank_crud.Enums;

    /// <summary>
    /// Provides helper methods for executing SQL queries and commands
    /// against a database using the specified <see cref="DatabaseProvider"/>.
    /// </summary>
    /// <remarks>
    /// Implementations of this interface should manage the database connection
    /// lifecycle internally, ensuring proper opening and disposal.
    /// </remarks>
    public interface IDbHelper
    {
        /// <summary>
        /// Executes a SQL query asynchronously and returns a sequence of mapped results.
        /// </summary>
        /// <typeparam name="T">The type to which the result rows will be mapped.</typeparam>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">Optional parameters for the query.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains an <see cref="IEnumerable{T}"/> with the query results.
        /// </returns>
        Task<IEnumerable<T>> QueryAsync<T>(DatabaseProvider provider, string sql, object? parameters = null);

        /// <summary>
        /// Executes a SQL query asynchronously and returns a single mapped result
        /// or <c>null</c> if no rows are returned.
        /// </summary>
        /// <typeparam name="T">The type to which the result row will be mapped.</typeparam>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL query to execute.</param>
        /// <param name="parameters">Optional parameters for the query.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains the mapped result or <c>null</c> if no match is found.
        /// </returns>
        Task<T?> QuerySingleAsync<T>(DatabaseProvider provider, string sql, object? parameters = null);

        /// <summary>
        /// Executes a SQL command asynchronously and returns the number of affected rows.
        /// </summary>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL command to execute.</param>
        /// <param name="parameters">Optional parameters for the command.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains the number of rows affected.
        /// </returns>
        Task<int> ExecuteAsync(DatabaseProvider provider, string sql, object? parameters = null);
    }
}

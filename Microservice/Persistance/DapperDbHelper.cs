// <copyright file="DapperDbHelper.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data;
    using System.Diagnostics.CodeAnalysis;
    using Ms_bank_crud.Persistance;
    using Ms_bank_crud.Enums;
    using Dapper;

    /// <summary>
    /// Provides a helper for executing SQL commands and queries using Dapper,
    /// with connections obtained through an <see cref="IDatabaseConnection"/> implementation.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DapperDbHelper : IDbHelper
    {
        private readonly IDatabaseConnection databaseConnection;

        /// <summary>
        /// Initializes a new instance of the <see cref="DapperDbHelper"/> class.
        /// </summary>
        /// <param name="databaseConnection">
        /// The database connection provider used to obtain <see cref="IDbConnection"/> instances.
        /// </param>
        public DapperDbHelper(IDatabaseConnection databaseConnection)
        {
            this.databaseConnection = databaseConnection;
        }

        /// <summary>
        /// Executes an asynchronous query and returns a sequence of elements of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the elements to be returned.</typeparam>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL query string to execute.</param>
        /// <param name="parameters">The parameters for the query, or <c>null</c> if none.</param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation, containing
        /// an <see cref="IEnumerable{T}"/> with the query results.
        /// </returns>
        public async Task<IEnumerable<T>> QueryAsync<T>(DatabaseProvider provider, string sql, object? parameters = null)
        {
            using IDbConnection connection = await this.databaseConnection.GetDatabaseConnectionAsync(provider);
            return await connection.QueryAsync<T>(sql, parameters);
        }

        /// <summary>
        /// Executes an asynchronous query and returns the first row mapped to <typeparamref name="T"/>,
        /// or the default value of <typeparamref name="T"/> if no row is found.
        /// </summary>
        /// <typeparam name="T">The type of the element to be returned.</typeparam>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL query string to execute.</param>
        /// <param name="parameters">The parameters for the query, or <c>null</c> if none.</param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation, containing
        /// the first row mapped to <typeparamref name="T"/> or <c>default</c> if not found.
        /// </returns>
        public async Task<T?> QuerySingleAsync<T>(DatabaseProvider provider, string sql, object? parameters = null)
        {
            using IDbConnection connection = await this.databaseConnection.GetDatabaseConnectionAsync(provider);
            return await connection.QueryFirstOrDefaultAsync<T>(sql, parameters);
        }

        /// <summary>
        /// Executes an asynchronous SQL command (such as INSERT, UPDATE)
        /// and returns the number of affected rows.
        /// </summary>
        /// <param name="provider">The database provider to use for the connection.</param>
        /// <param name="sql">The SQL command string to execute.</param>
        /// <param name="parameters">The parameters for the command, or <c>null</c> if none.</param>
        /// <returns>
        /// A <see cref="Task"/> representing the asynchronous operation, containing
        /// the number of rows affected by the command.
        /// </returns>
        public async Task<int> ExecuteAsync(DatabaseProvider provider, string sql, object? parameters = null)
        {
            using IDbConnection connection = await this.databaseConnection.GetDatabaseConnectionAsync(provider);
            return await connection.ExecuteAsync(sql, parameters);
        }
    }
}

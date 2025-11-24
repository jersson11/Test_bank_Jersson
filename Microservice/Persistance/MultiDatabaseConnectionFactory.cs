// <copyright file="MultiDatabaseConnectionFactory.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data.Common;
    using System.Diagnostics.CodeAnalysis;
    using Ms_bank_crud.Persistance;
    using Ms_bank_crud.Enums;
    using Microsoft.Data.SqlClient;
    using Npgsql;

    /// <summary>
    /// Factory for creating SQL Server or PostgreSQL connections.
    /// Connection strings are loaded from environment variables:
    /// <list type="bullet">
    ///   <item><c>DB_SQLSERVER</c> for SQL Server</item>
    ///   <item><c>DB_POSTGRES</c> for PostgreSQL</item>
    /// </list>
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class MultiDatabaseConnectionFactory : IDbConnectionFactory
    {
        private readonly string sqlServerConnectionString;
        private readonly string postgresConnectionString;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiDatabaseConnectionFactory"/> class.
        /// Loads connection strings from environment variables.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when one or both required environment variables are missing.
        /// </exception>
        public MultiDatabaseConnectionFactory()
        {
            this.sqlServerConnectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                ?? throw new InvalidOperationException("Missing environment variable: CONNECTION_STRING");

            this.postgresConnectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING_POSTGRES")
                ?? throw new InvalidOperationException("Missing environment variable: CONNECTION_STRING_POSTGRES");
        }

        /// <summary>
        /// Creates and opens a database connection for the specified provider.
        /// </summary>
        /// <param name="provider">The database provider type.</param>
        /// <returns>An open <see cref="DbConnection"/> for the requested provider.</returns>
        /// <exception cref="NotSupportedException">
        /// Thrown when the provider type is not recognized.
        /// </exception>
        public async Task<DbConnection> CreateConnectionAsync(DatabaseProvider provider)
        {
            DbConnection connection = provider switch
            {
                DatabaseProvider.SqlServer => new SqlConnection(this.sqlServerConnectionString),
                DatabaseProvider.Postgres => new NpgsqlConnection(this.postgresConnectionString),
                _ => throw new NotSupportedException($"Unsupported provider: {provider}")
            };

            await connection.OpenAsync();
            return connection;
        }
    }
}

// <copyright file="IDatabaseConnection.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data;
    using System.Threading.Tasks;
    using Ms_bank_crud.Enums;

    /// <summary>
    /// Defines a contract for obtaining a database connection asynchronously
    /// for a specific database provider.
    /// </summary>
    public interface IDatabaseConnection
    {
        /// <summary>
        /// Asynchronously retrieves a new database connection instance
        /// for the specified provider.
        /// </summary>
        /// <param name="provider">
        /// The database provider type (e.g., SQL Server or PostgreSQL).
        /// </param>
        /// <returns>
        /// A task representing the asynchronous operation, with a result of type <see cref="IDbConnection"/>.
        /// </returns>
        Task<IDbConnection> GetDatabaseConnectionAsync(DatabaseProvider provider);
    }
}

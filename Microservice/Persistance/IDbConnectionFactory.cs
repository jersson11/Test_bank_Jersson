// <copyright file="IDbConnectionFactory.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data.Common;
    using System.Threading.Tasks;
    using Ms_bank_crud.Enums;

    /// <summary>
    /// Factory interface to create database connections.
    /// Supports both SQL Server and PostgreSQL providers.
    /// </summary>
    public interface IDbConnectionFactory
    {
        /// <summary>
        /// Creates a new database connection asynchronously
        /// for the specified database provider.
        /// </summary>
        /// <param name="provider">
        /// The type of database provider to connect to.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous creation of a database connection.
        /// </returns>
        Task<DbConnection> CreateConnectionAsync(DatabaseProvider provider);
    }
}

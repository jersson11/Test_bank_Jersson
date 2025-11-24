// <copyright file="DatabaseConnection.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data;
    using System.Threading.Tasks;
    using Ms_bank_crud.Enums;
    using Ms_bank_crud.Persistance;

    /// <summary>
    /// Provides access to database connections through a factory.
    /// </summary>
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly IDbConnectionFactory factory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseConnection"/> class
        /// using the specified connection factory.
        /// </summary>
        /// <param name="factory">
        /// The factory used to create database connection instances.
        /// </param>
        public DatabaseConnection(IDbConnectionFactory factory)
        {
            this.factory = factory;
        }

        /// <summary>
        /// Returns a database connection asynchronously for the specified provider.
        /// </summary>
        /// <param name="provider">
        /// The type of database provider to connect to.
        /// </param>
        /// <returns>
        /// A <see cref="Task{IDbConnection}"/> representing the asynchronous operation.
        /// </returns>
        public async Task<IDbConnection> GetDatabaseConnectionAsync(DatabaseProvider provider)
        {
            return await this.factory.CreateConnectionAsync(provider);
        }
    }
}

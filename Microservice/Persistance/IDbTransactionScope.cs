// <copyright file="IDbTransactionScope.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data;

    /// <summary>
    /// Defines the contract for managing a database transaction scope.
    /// </summary>
    /// <remarks>
    /// Implementations should ensure that the underlying database connection
    /// is opened before beginning a transaction and properly disposed after
    /// the transaction completes or is rolled back.
    /// </remarks>
    public interface IDbTransactionScope : IDisposable
    {
        /// <summary>
        /// Gets the active database transaction.
        /// </summary>
        IDbTransaction Transaction { get; }

        /// <summary>
        /// Gets the database connection associated with the transaction.
        /// </summary>
        IDbConnection Connection { get; }

        /// <summary>
        /// Commits the transaction, saving all pending changes to the database.
        /// </summary>
        void Commit();

        /// <summary>
        /// Rolls back the transaction, discarding all pending changes.
        /// </summary>
        void Rollback();
    }
}

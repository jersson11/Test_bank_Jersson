// <copyright file="DapperTransactionScope.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Persistance
{
    using System.Data;

    /// <summary>
    /// Represents a transactional scope for executing multiple Dapper commands
    /// against the same database connection within a single transaction.
    /// </summary>
    /// <remarks>
    /// This class ensures that both the connection and transaction are properly opened
    /// and disposed. Use <see cref="Commit"/> to persist changes or <see cref="Rollback"/>
    /// to discard them before disposal.
    /// </remarks>
    public class DapperTransactionScope : IDbTransactionScope
    {
        private bool disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="DapperTransactionScope"/> class.
        /// Opens the provided connection (if not already open) and begins a new transaction.
        /// </summary>
        /// <param name="connection">The database connection to use for the transaction.</param>
        public DapperTransactionScope(IDbConnection connection)
        {
            this.Connection = connection;
            if (this.Connection.State != ConnectionState.Open)
            {
                this.Connection.Open();
            }

            this.Transaction = this.Connection.BeginTransaction();
        }

        /// <summary>
        /// Gets the active database transaction.
        /// </summary>
        public IDbTransaction Transaction { get; }

        /// <summary>
        /// Gets the database connection associated with this transaction scope.
        /// </summary>
        public IDbConnection Connection { get; }

        /// <summary>
        /// Commits all changes made during the transaction to the database.
        /// </summary>
        public void Commit()
        {
            this.Transaction.Commit();
        }

        /// <summary>
        /// Rolls back all changes made during the transaction.
        /// </summary>
        public void Rollback()
        {
            this.Transaction.Rollback();
        }

        /// <summary>
        /// Disposes the transaction and the associated connection.
        /// If already disposed, subsequent calls have no effect.
        /// </summary>
        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.Transaction.Dispose();
            this.Connection.Dispose();
            this.disposed = true;
        }
    }
}

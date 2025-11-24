// <copyright file="DapperTransactionScopeTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.Persistance
{
    using System.Data;
    using Ms_bank_crud.Persistance;
    using Moq;

    /// <summary>
    /// Contains unit tests for the <see cref="DapperTransactionScope"/> class.
    /// These tests verify that commit, rollback, and disposal operations
    /// are correctly delegated to the underlying <see cref="IDbTransaction"/>
    /// and <see cref="IDbConnection"/>.
    /// </summary>
    [TestClass]
    public class DapperTransactionScopeTests
    {
        private Mock<IDbConnection> mockConnection = null!;
        private Mock<IDbTransaction> mockTransaction = null!;

        /// <summary>
        /// Initializes mocks for <see cref="IDbConnection"/> and <see cref="IDbTransaction"/>
        /// before each test. Sets up the connection to return the mock transaction
        /// when <see cref="IDbConnection.BeginTransaction"/> is called, and ensures
        /// the connection state transitions from closed to open when <see cref="IDbConnection.Open"/> is invoked.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.mockTransaction = new Mock<IDbTransaction>();
            this.mockConnection = new Mock<IDbConnection>();

            // Return the mock transaction when BeginTransaction is called
            this.mockConnection
                .Setup(c => c.BeginTransaction())
                .Returns(this.mockTransaction.Object);

            // Make sure state is closed initially
            this.mockConnection.Setup(c => c.State).Returns(ConnectionState.Closed);

            // Open sets state to Open
            this.mockConnection.Setup(c => c.Open()).Callback(() =>
                this.mockConnection.Setup(c => c.State).Returns(ConnectionState.Open));
        }

        /// <summary>
        /// Verifies that calling <see cref="DapperTransactionScope.Commit"/>
        /// invokes <see cref="IDbTransaction.Commit"/> exactly once.
        /// </summary>
        [TestMethod]
        public void Commit_CallsTransactionCommit()
        {
            using var scope = new DapperTransactionScope(this.mockConnection.Object);

            scope.Commit();

            this.mockTransaction.Verify(t => t.Commit(), Times.Once);
        }

        /// <summary>
        /// Verifies that calling <see cref="DapperTransactionScope.Rollback"/>
        /// invokes <see cref="IDbTransaction.Rollback"/> exactly once.
        /// </summary>
        [TestMethod]
        public void Rollback_CallsTransactionRollback()
        {
            using var scope = new DapperTransactionScope(this.mockConnection.Object);

            scope.Rollback();

            this.mockTransaction.Verify(t => t.Rollback(), Times.Once);
        }

        /// <summary>
        /// Verifies that disposing the transaction scope properly disposes both
        /// the <see cref="IDbTransaction"/> and <see cref="IDbConnection"/>.
        /// </summary>
        [TestMethod]
        public void Dispose_CallsTransactionAndConnectionDispose()
        {
            var scope = new DapperTransactionScope(this.mockConnection.Object);
            scope.Dispose();

            this.mockTransaction.Verify(t => t.Dispose(), Times.Once);
            this.mockConnection.Verify(c => c.Dispose(), Times.Once);
        }

        /// <summary>
        /// Verifies that calling <see cref="DapperTransactionScope.Dispose"/> multiple times
        /// does not throw and disposes the transaction and connection exactly once.
        /// </summary>
        [TestMethod]
        public void Dispose_CalledTwice_DoesNotThrow()
        {
            var scope = new DapperTransactionScope(this.mockConnection.Object);
            scope.Dispose();
            scope.Dispose(); // second call should be ignored

            this.mockTransaction.Verify(t => t.Dispose(), Times.Once);
            this.mockConnection.Verify(c => c.Dispose(), Times.Once);
        }
    }
}

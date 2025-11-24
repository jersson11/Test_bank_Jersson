// <copyright file="DatabaseConnectionTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.Persistance
{
    using System.Data.Common;
    using System.Threading.Tasks;
    using Ms_bank_crud.Persistance;
    using Ms_bank_crud.Enums;
    using Moq;

    /// <summary>
    /// Contains unit tests for the <see cref="DatabaseConnection"/> class.
    /// </summary>
    [TestClass]
    public class DatabaseConnectionTests
    {
        /// <summary>
        /// Verifies that <see cref="DatabaseConnection.GetDatabaseConnectionAsync(DatabaseProvider)"/>
        /// returns a non-null connection created by the provided <see cref="IDbConnectionFactory"/>.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [TestMethod]
        public async Task GetDatabaseConnectionAsync_ShouldReturnMockConnection_ForSqlServer()
        {
            // Arrange
            var provider = DatabaseProvider.SqlServer;

            var mockFactory = new Mock<IDbConnectionFactory>();
            var mockConn = new Mock<DbConnection>();

            mockFactory
                .Setup(f => f.CreateConnectionAsync(provider))
                .ReturnsAsync(mockConn.Object);

            var dbConn = new DatabaseConnection(mockFactory.Object);

            // Act
            var connection = await dbConn.GetDatabaseConnectionAsync(provider);

            // Assert
            Assert.IsNotNull(connection);
            mockFactory.Verify(f => f.CreateConnectionAsync(provider), Times.Once);
        }

        /// <summary>
        /// Verifies that <see cref="DatabaseConnection.GetDatabaseConnectionAsync(DatabaseProvider)"/>
        /// works for PostgreSQL provider.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [TestMethod]
        public async Task GetDatabaseConnectionAsync_ShouldReturnMockConnection_ForPostgreSql()
        {
            // Arrange
            var provider = DatabaseProvider.Postgres;

            var mockFactory = new Mock<IDbConnectionFactory>();
            var mockConn = new Mock<DbConnection>();

            mockFactory
                .Setup(f => f.CreateConnectionAsync(provider))
                .ReturnsAsync(mockConn.Object);

            var dbConn = new DatabaseConnection(mockFactory.Object);

            // Act
            var connection = await dbConn.GetDatabaseConnectionAsync(provider);

            // Assert
            Assert.IsNotNull(connection);
            mockFactory.Verify(f => f.CreateConnectionAsync(provider), Times.Once);
        }
    }
}

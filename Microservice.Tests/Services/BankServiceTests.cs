// <copyright file="BankServiceTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.Services
{
    using Ms_bank_crud.Repositories;
    using Ms_bank_crud.Services;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Moq;

    /// <summary>
    /// Contains unit tests for the <see cref="BankService"/> class.
    /// </summary>
    [TestClass]
    public class BankServiceTests
    {
        private MockRepository mockRepository;

        private Mock<IBankRepository> mockIEntityRepository;

        /// <summary>
        /// Initializes the test environment and creates strict mocks for dependencies.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.mockRepository = new MockRepository(MockBehavior.Strict);

            this.mockIEntityRepository = this.mockRepository.Create<IBankRepository>();
        }

        /// <summary>
        /// Example test method for <see cref="BankService"/>.
        /// This is a placeholder and should be replaced with actual test logic.
        /// </summary>
        [TestMethod]
        public void TestMethod1()
        {
            // Arrange
            var service = this.CreateService();

            // Act

            // Assert
            // Assert.Fail();
            this.mockRepository.VerifyAll();
        }

        /// <summary>
        /// Creates an instance of <see cref="BankService"/> using configured mocks.
        /// </summary>
        /// <returns>A new <see cref="BankService"/> instance with mocked dependencies.</returns>
        private BankService CreateService()
        {
            return new BankService(
                this.mockIEntityRepository.Object);
        }
    }
}

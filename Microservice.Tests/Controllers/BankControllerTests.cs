// <copyright file="BankControllerTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.Controllers
{
    using Ms_bank_crud.Controllers;
    using Ms_bank_crud.Services;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Moq;

    /// <summary>
    /// Contains unit tests for the <see cref="BankController"/> class.
    /// </summary>
    [TestClass]
    public class BankControllerTests
    {
        private MockRepository mockRepository;

        private Mock<IBankService> mockIEntityService;

        /// <summary>
        /// Initializes mocks and other resources before each test is run.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.mockRepository = new MockRepository(MockBehavior.Strict);

            this.mockIEntityService = this.mockRepository.Create<IBankService>();
        }

        /// <summary>
        /// Example test method. This test is currently a placeholder and should be implemented.
        /// </summary>
        [TestMethod]
        public void TestMethod1()
        {
            // Arrange
            var nameController__Controller = this.CreateBankController();

            // Act

            // Assert
            // Assert.Fail();
            this.mockRepository.VerifyAll();
        }

        /// <summary>
        /// Creates a new instance of <see cref="BankController"/> using configured mocks.
        /// </summary>
        /// <returns>A <see cref="BankController"/> instance with mocked dependencies.</returns>
        private BankController CreateBankController()
        {
            return new BankController(
                this.mockIEntityService.Object);
        }
    }
}

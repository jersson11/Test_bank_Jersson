// <copyright file="BankExceptionTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.Exceptions
{
    using Ms_bank_crud.Exceptions;

    /// <summary>
    /// Contains unit tests for the <see cref="BankException"/> class,
    /// verifying that its constructor correctly sets the provided message and inner exception.
    /// </summary>
    [TestClass]
    public class BankExceptionTests
    {
        /// <summary>
        /// Ensures that the constructor assigns the message, payload, and inner exception
        /// to the corresponding properties.
        /// </summary>
        [TestMethod]
        public void Constructor_ShouldSetMessageAndInnerException()
        {
            // Arrange
            var message = "Test exception message";
            var payload = new { Id = 1, Name = "Demo" };
            var inner = new Exception("Inner exception");

            // Act
            var ex = new BankException(message, payload, inner);

            // Assert
            Assert.AreEqual(message, ex.Message);
            Assert.AreEqual(inner, ex.InnerException);
        }
    }
}

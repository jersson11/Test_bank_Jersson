// <copyright file="ApiResponseTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.DTOs
{
    using System.Net;
    using Ms_bank_crud.DTOs;

    /// <summary>
    /// Contains unit tests for the <see cref="ApiResponse{T}"/> class,
    /// verifying correct initialization and property assignment
    /// across different constructor overloads.
    /// </summary>
    [TestClass]
    public class ApiResponseTests
    {
        /// <summary>
        /// Verifies that the default constructor initializes
        /// <see cref="ApiResponse{T}.Data"/> to <c>null</c> and
        /// <see cref="ApiResponse{T}.Errors"/> to an empty collection.
        /// </summary>
        [TestMethod]
        public void Constructor_Default_ShouldInitialize()
        {
            var response = new ApiResponse<string>();
            Assert.IsNull(response.Data);
            Assert.AreEqual(0, response.Errors.Count);
        }

        /// <summary>
        /// Verifies that the constructor accepting data sets the
        /// <see cref="ApiResponse{T}.Data"/> and <see cref="ApiResponse{T}.StatusCode"/>
        /// properties correctly.
        /// </summary>
        [TestMethod]
        public void Constructor_WithData_ShouldSetDataAndStatus()
        {
            var response = new ApiResponse<string>("Test data", HttpStatusCode.Created);
            Assert.AreEqual("Test data", response.Data);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        /// <summary>
        /// Verifies that the constructor accepting an error list
        /// sets the <see cref="ApiResponse{T}.Errors"/> and <see cref="ApiResponse{T}.StatusCode"/>
        /// properties correctly.
        /// </summary>
        [TestMethod]
        public void Constructor_WithErrors_ShouldSetErrorsAndStatus()
        {
            var errors = new List<string> { "Error1", "Error2" };
            var response = new ApiResponse<string>(errors, HttpStatusCode.BadRequest);
            CollectionAssert.AreEqual(errors, response.Errors);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that passing a null or empty error list
        /// results in <see cref="ApiResponse{T}.Errors"/> being initialized
        /// to an empty collection.
        /// </summary>
        [TestMethod]
        public void Constructor_WithNullErrors_ShouldInitializeEmptyList()
        {
            var response = new ApiResponse<string>(new List<string>(), HttpStatusCode.BadRequest);
            Assert.AreEqual(0, response.Errors.Count);
        }
    }
}
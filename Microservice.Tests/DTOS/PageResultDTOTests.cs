// <copyright file="PageResultDTOTests.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Tests.DTOs
{
    using Ms_bank_crud.DTOs;

    /// <summary>
    /// Contains unit tests for the <see cref="PageResultDTO"/> class,
    /// verifying that its properties can be set and retrieved correctly.
    /// </summary>
    [TestClass]
    public class PageResultDTOTests
    {
        /// <summary>
        /// Ensures that <see cref="PageResultDTO.TotalCount"/>,
        /// <see cref="PageResultDTO.PageNumber"/>, and <see cref="PageResultDTO.PageSize"/>
        /// are correctly assigned and returned.
        /// </summary>
        [TestMethod]
        public void Properties_ShouldBeSetAndRetrieved()
        {
            var dto = new PageResultDTO
            {
                TotalCount = 100,
                PageNumber = 2,
                PageSize = 50,
            };

            Assert.AreEqual(100, dto.TotalCount);
            Assert.AreEqual(2, dto.PageNumber);
            Assert.AreEqual(50, dto.PageSize);
        }
    }
}
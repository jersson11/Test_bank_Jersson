// <copyright file="PageResultDTO.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.DTOs
{
    /// <summary>
    /// Represents a base Data Transfer Object (DTO) for paginated results.
    /// This class provides basic pagination metadata such as total item count,
    /// current page number, and page size.
    /// </summary>
    public class PageResultDTO
    {
        /// <summary>
        /// Gets or sets the total number of items available across all pages.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the current page number being returned.
        /// Page numbering typically starts at 1.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the number of items included per page.
        /// </summary>
        public int PageSize { get; set; }
    }
}

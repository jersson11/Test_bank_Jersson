// <copyright file="ITransactionService.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Services
{
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;

    /// <summary>
    /// Service interface for managing transaction operations.
    /// </summary>
    public interface ITransactionService
    {
        /// <summary>
        /// Retrieves all transactions from the database.
        /// </summary>
        /// <returns>A collection of all transactions mapped to response DTOs.</returns>
        Task<IEnumerable<TransactionResponseDto>> GetAllAsync();

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction mapped to a response DTO if found, otherwise null.</returns>
        Task<TransactionResponseDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all transactions for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A collection of transactions for the specified user mapped to response DTOs.</returns>
        Task<IEnumerable<TransactionResponseDto>> GetByUserIdAsync(Guid userId);

        /// <summary>
        /// Creates a new transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity to create.</param>
        /// <returns>The created transaction mapped to a response DTO.</returns>
        Task<TransactionResponseDto> CreateAsync(Transaction transaction);

        /// <summary>
        /// Gets a transaction entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction entity if found, otherwise null.</returns>
        Task<Transaction?> GetEntityByIdAsync(Guid id);

        /// <summary>
        /// Updates an existing transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity with updated information.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAsync(Transaction transaction);

        /// <summary>
        /// Deletes a transaction from the database.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);
    }
}

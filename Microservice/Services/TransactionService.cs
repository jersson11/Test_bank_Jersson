// <copyright file="TransactionService.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Services
{
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;
    using Ms_bank_crud.Repositories;

    /// <summary>
    /// Service for managing transaction operations.
    /// Provides business logic for creating, reading, updating, and deleting transactions.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository transactionRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionService"/> class.
        /// </summary>
        /// <param name="transactionRepository">The transaction repository for data access.</param>
        public TransactionService(ITransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
        }

        /// <summary>
        /// Retrieves all transactions from the database.
        /// </summary>
        /// <returns>A collection of all transactions mapped to response DTOs.</returns>
        public async Task<IEnumerable<TransactionResponseDto>> GetAllAsync()
        {
            var transactions = await this.transactionRepository.GetAllAsync();
            return transactions.Select(this.Map);
        }

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction mapped to a response DTO if found, otherwise null.</returns>
        public async Task<TransactionResponseDto?> GetByIdAsync(Guid id)
        {
            var transaction = await this.transactionRepository.GetByIdAsync(id);
            return transaction == null ? null : this.Map(transaction);
        }

        /// <summary>
        /// Retrieves all transactions for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A collection of transactions for the specified user mapped to response DTOs.</returns>
        public async Task<IEnumerable<TransactionResponseDto>> GetByUserIdAsync(Guid userId)
        {
            var transactions = await this.transactionRepository.GetByUserIdAsync(userId);
            return transactions.Select(this.Map);
        }

        /// <summary>
        /// Creates a new transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity to create.</param>
        /// <returns>The created transaction mapped to a response DTO.</returns>
        public async Task<TransactionResponseDto> CreateAsync(Transaction transaction)
        {
            await this.transactionRepository.CreateAsync(transaction);
            return this.Map(transaction);
        }

        /// <summary>
        /// Gets a transaction entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction entity if found, otherwise null.</returns>
        public async Task<Transaction?> GetEntityByIdAsync(Guid id)
        {
            return await this.transactionRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Updates an existing transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity with updated information.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateAsync(Transaction transaction)
        {
            await this.transactionRepository.UpdateAsync(transaction);
        }

        /// <summary>
        /// Deletes a transaction from the database.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task DeleteAsync(Guid id)
        {
            await this.transactionRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Maps a Transaction entity to a TransactionResponseDto.
        /// </summary>
        /// <param name="transaction">The transaction entity to map.</param>
        /// <returns>A TransactionResponseDto containing the mapped data.</returns>
        private TransactionResponseDto Map(Transaction transaction) =>
            new TransactionResponseDto
            {
                Id = transaction.Id,
                UserId = transaction.UserId,
                Amount = transaction.Amount,
                Description = transaction.Description,
                CreatedAt = transaction.CreatedAt
            };
    }
}

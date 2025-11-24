namespace Ms_bank_crud.Repositories
{
    using Ms_bank_crud.Entities;

    /// <summary>
    /// Repository interface for managing Transaction entities.
    /// </summary>
    public interface ITransactionRepository
    {
        /// <summary>
        /// Retrieves all transactions from the database.
        /// </summary>
        /// <returns>A collection of all transactions.</returns>
        Task<IEnumerable<Transaction>> GetAllAsync();

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction if found, otherwise null.</returns>
        Task<Transaction?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves all transactions for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A collection of transactions for the specified user.</returns>
        Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId);

        /// <summary>
        /// Creates a new transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity to create.</param>
        /// <returns>The created transaction entity.</returns>
        Task<Transaction> CreateAsync(Transaction transaction);

        /// <summary>
        /// Updates an existing transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity with updated information.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAsync(Transaction transaction);

        /// <summary>
        /// Deletes a transaction from the database by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);
    }
}

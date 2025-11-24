// <copyright file="TransactionRepository.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Repositories
{
    using System;
    using Ms_bank_crud.Entities;
    using Ms_bank_crud.Enums;
    using Ms_bank_crud.Persistance;

    /// <summary>
    /// Repository for managing Transaction entities in the database.
    /// Uses IDbHelper wrapper for database operations instead of direct Dapper access.
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly IDbHelper dbHelper;
        private readonly DatabaseProvider databaseProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionRepository"/> class.
        /// </summary>
        /// <param name="dbHelper">The database helper for executing SQL queries and commands.</param>
        /// <param name="databaseProvider">The database provider to use (defaults to SqlServer).</param>
        public TransactionRepository(IDbHelper dbHelper, DatabaseProvider databaseProvider = DatabaseProvider.SqlServer)
        {
            this.dbHelper = dbHelper;
            this.databaseProvider = databaseProvider;
        }

        /// <summary>
        /// Retrieves all transactions from the database.
        /// </summary>
        /// <returns>A collection of all transactions.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<IEnumerable<Transaction>> GetAllAsync()
        {
            try
            {
                // Especificar columnas explícitamente para prevenir problemas de mapeo y mejorar seguridad
                var sql = @"
                    SELECT 
                        Id,
                        UserId,
                        Amount,
                        Description,
                        CreatedAt
                    FROM [dbo].[Transactions]";
                return await this.dbHelper.QueryAsync<Transaction>(this.databaseProvider, sql);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener todas las transacciones: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction.</param>
        /// <returns>The transaction if found, otherwise null.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<Transaction?> GetByIdAsync(Guid id)
        {
            try
            {
                // Usar parámetro @Id para prevenir inyección SQL
                var sql = @"
                    SELECT 
                        Id,
                        UserId,
                        Amount,
                        Description,
                        CreatedAt
                    FROM [dbo].[Transactions] 
                    WHERE Id = @Id";
                return await this.dbHelper.QuerySingleAsync<Transaction>(this.databaseProvider, sql, new { Id = id });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener transacción con id {id}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves all transactions for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>A collection of transactions for the specified user.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId)
        {
            try
            {
                // Usar parámetro @UserId para prevenir inyección SQL
                var sql = @"
                    SELECT 
                        Id,
                        UserId,
                        Amount,
                        Description,
                        CreatedAt
                    FROM [dbo].[Transactions] 
                    WHERE UserId = @UserId";
                return await this.dbHelper.QueryAsync<Transaction>(this.databaseProvider, sql, new { UserId = userId });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener transacciones del usuario {userId}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Creates a new transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity to create.</param>
        /// <returns>The created transaction entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when transaction is null.</exception>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            try
            {
                if (transaction == null)
                {
                    throw new ArgumentNullException(nameof(transaction), "La transacción no puede ser nula");
                }

                // Todos los valores se pasan como parámetros para prevenir inyección SQL
                var sql = @"
                    INSERT INTO [dbo].[Transactions] 
                        (Id, UserId, Amount, Description, CreatedAt)
                    VALUES 
                        (@Id, @UserId, @Amount, @Description, @CreatedAt)";

                // Dapper mapea automáticamente las propiedades del objeto a los parámetros
                await this.dbHelper.ExecuteAsync(this.databaseProvider, sql, transaction);
                return transaction;
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear transacción: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates an existing transaction in the database.
        /// </summary>
        /// <param name="transaction">The transaction entity with updated information.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="ArgumentNullException">Thrown when transaction is null.</exception>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task UpdateAsync(Transaction transaction)
        {
            try
            {
                if (transaction == null)
                {
                    throw new ArgumentNullException(nameof(transaction), "La transacción no puede ser nula");
                }

                // Todos los valores se pasan como parámetros para prevenir inyección SQL
                var sql = @"
                    UPDATE [dbo].[Transactions]
                    SET 
                        Amount = @Amount,
                        Description = @Description
                    WHERE Id = @Id";

                // Dapper mapea automáticamente las propiedades del objeto a los parámetros
                await this.dbHelper.ExecuteAsync(this.databaseProvider, sql, transaction);
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar transacción con id {transaction?.Id}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deletes a transaction from the database by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the transaction to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task DeleteAsync(Guid id)
        {
            try
            {
                // Usar parámetro @Id para prevenir inyección SQL
                var sql = "DELETE FROM [dbo].[Transactions] WHERE Id = @Id";
                // El parámetro se pasa como objeto anónimo, Dapper lo maneja de forma segura
                await this.dbHelper.ExecuteAsync(this.databaseProvider, sql, new { Id = id });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar transacción con id {id}: {ex.Message}", ex);
            }
        }
    }
}

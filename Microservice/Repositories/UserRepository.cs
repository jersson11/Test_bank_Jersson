// <copyright file="UserRepository.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Repositories
{
    using System;
    using Ms_bank_crud.Entities;
    using Ms_bank_crud.Enums;
    using Ms_bank_crud.Persistance;

    /// <summary>
    /// Repository for managing User entities in the database.
    /// Uses IDbHelper wrapper for database operations instead of direct Dapper access.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly IDbHelper dbHelper;
        private readonly DatabaseProvider databaseProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> class.
        /// </summary>
        /// <param name="dbHelper">The database helper for executing SQL queries and commands.</param>
        /// <param name="databaseProvider">The database provider to use (defaults to SqlServer).</param>
        public UserRepository(IDbHelper dbHelper, DatabaseProvider databaseProvider = DatabaseProvider.SqlServer)
        {
            this.dbHelper = dbHelper;
            this.databaseProvider = databaseProvider;
        }

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A collection of all users.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            try
            {
                // Especificar columnas explícitamente para prevenir problemas de mapeo y mejorar seguridad
                var sql = @"
                    SELECT 
                        Id,
                        Username,
                        PasswordHash,
                        PasswordSalt,
                        CreatedAt
                    FROM [dbo].[Users]";
                return await this.dbHelper.QueryAsync<User>(this.databaseProvider, sql);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener todos los usuarios: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <returns>The user if found, otherwise null.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<User?> GetByIdAsync(Guid id)
        {
            try
            {
                // Usar parámetro @Id para prevenir inyección SQL
                var sql = @"
                    SELECT 
                        Id,
                        Username,
                        PasswordHash,
                        PasswordSalt,
                        CreatedAt
                    FROM [dbo].[Users] 
                    WHERE Id = @Id";
                return await this.dbHelper.QuerySingleAsync<User>(this.databaseProvider, sql, new { Id = id });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario con id {id}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves a user by their username.
        /// </summary>
        /// <param name="username">The username to search for.</param>
        /// <returns>The user if found, otherwise null.</returns>
        /// <exception cref="ArgumentNullException">Thrown when username is null or empty.</exception>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<User?> GetByUsernameAsync(string username)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    throw new ArgumentNullException(nameof(username), "El nombre de usuario no puede ser nulo o vacío");
                }

                // Usar parámetro @Username para prevenir inyección SQL
                var sql = @"
                    SELECT 
                        Id,
                        Username,
                        PasswordHash,
                        PasswordSalt,
                        CreatedAt
                    FROM [dbo].[Users] 
                    WHERE Username = @Username";
                // El parámetro se pasa como objeto anónimo, Dapper lo maneja de forma segura
                return await this.dbHelper.QuerySingleAsync<User>(this.databaseProvider, sql, new { Username = username });
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario con username '{username}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Creates a new user in the database.
        /// </summary>
        /// <param name="user">The user entity to create.</param>
        /// <returns>The created user entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when user is null.</exception>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task<User> CreateAsync(User user)
        {
            try
            {
                if (user == null)
                {
                    throw new ArgumentNullException(nameof(user), "El usuario no puede ser nulo");
                }

                // Todos los valores se pasan como parámetros para prevenir inyección SQL
                var sql = @"
                    INSERT INTO [dbo].[Users] 
                        (Id, Username, PasswordHash, PasswordSalt, CreatedAt)
                    VALUES 
                        (@Id, @Username, @PasswordHash, @PasswordSalt, @CreatedAt)";

                // Dapper mapea automáticamente las propiedades del objeto a los parámetros
                await this.dbHelper.ExecuteAsync(this.databaseProvider, sql, user);
                return user;
            }
            catch (ArgumentNullException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear usuario: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deletes a user from the database by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="Exception">Thrown when a database error occurs.</exception>
        public async Task DeleteAsync(Guid id)
        {
            try
            {
                // Usar parámetro @Id para prevenir inyección SQL
                var sql = "DELETE FROM [dbo].[Users] WHERE Id = @Id";
                // El parámetro se pasa como objeto anónimo, Dapper lo maneja de forma segura
                await this.dbHelper.ExecuteAsync(this.databaseProvider, sql, new { Id = id });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar usuario con id {id}: {ex.Message}", ex);
            }
        }
    }
}

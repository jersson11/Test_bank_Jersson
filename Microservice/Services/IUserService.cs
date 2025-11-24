// <copyright file="IUserService.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Services
{
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;

    /// <summary>
    /// Service interface for managing user operations.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A collection of all users mapped to response DTOs.</returns>
        Task<IEnumerable<UserResponseDto>> GetAllAsync();

        /// <summary>
        /// Retrieves a user by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <returns>The user mapped to a response DTO if found, otherwise null.</returns>
        Task<UserResponseDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Creates a new user in the database.
        /// </summary>
        /// <param name="user">The user entity to create.</param>
        /// <returns>The created user mapped to a response DTO.</returns>
        Task<UserResponseDto> CreateAsync(User user);

        /// <summary>
        /// Deletes a user from the database.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);
    }
}

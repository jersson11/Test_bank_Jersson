// <copyright file="UserService.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Services
{
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;
    using Ms_bank_crud.Repositories;

    /// <summary>
    /// Service for managing user operations.
    /// Provides business logic for creating, reading, and deleting users.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordHasher passwordHasher;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="userRepository">The user repository for data access.</param>
        /// <param name="passwordHasher">The password hasher service for password encryption.</param>
        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
        }

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A collection of all users mapped to response DTOs.</returns>
        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await this.userRepository.GetAllAsync();

            return users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                CreatedAt = u.CreatedAt
            });
        }

        /// <summary>
        /// Retrieves a user by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <returns>The user mapped to a response DTO if found, otherwise null.</returns>
        public async Task<UserResponseDto?> GetByIdAsync(Guid id)
        {
            var user = await this.userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                CreatedAt = user.CreatedAt
            };
        }

        /// <summary>
        /// Creates a new user in the database.
        /// </summary>
        /// <param name="user">The user entity to create.</param>
        /// <returns>The created user mapped to a response DTO.</returns>
        public async Task<UserResponseDto> CreateAsync(User user)
        {
            await this.userRepository.CreateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                CreatedAt = user.CreatedAt
            };
        }

        /// <summary>
        /// Deletes a user from the database.
        /// </summary>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task DeleteAsync(Guid id)
        {
            await this.userRepository.DeleteAsync(id);
        }
    }
}

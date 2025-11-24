// <copyright file="UserMapper.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Mapping
{
    using System;
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;

    /// <summary>
    /// Mapper for converting User DTOs to Entities.
    /// Handles the mapping logic including assignment of default values like Guid.NewGuid() and DateTime.UtcNow.
    /// </summary>
    public static class UserMapper
    {
        /// <summary>
        /// Maps a UserCreateDto to a User entity.
        /// Assigns a new GUID and current UTC timestamp.
        /// Note: Password hashing should be done in the service layer before calling this mapper.
        /// </summary>
        /// <param name="dto">The data transfer object containing user information.</param>
        /// <param name="passwordHash">The hashed password.</param>
        /// <param name="passwordSalt">The password salt.</param>
        /// <returns>A User entity with assigned values.</returns>
        /// <exception cref="ArgumentNullException">Thrown when dto, passwordHash, or passwordSalt is null.</exception>
        public static User ToEntity(UserCreateDto dto, string passwordHash, string passwordSalt)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "El DTO de usuario no puede ser nulo");
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentNullException(nameof(passwordHash), "El hash de contraseña no puede ser nulo o vacío");
            }

            if (string.IsNullOrWhiteSpace(passwordSalt))
            {
                throw new ArgumentNullException(nameof(passwordSalt), "El salt de contraseña no puede ser nulo o vacío");
            }

            return new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}


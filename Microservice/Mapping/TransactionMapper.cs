// <copyright file="TransactionMapper.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Mapping
{
    using System;
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;

    /// <summary>
    /// Mapper for converting Transaction DTOs to Entities.
    /// Handles the mapping logic including assignment of default values like Guid.NewGuid() and DateTime.UtcNow.
    /// </summary>
    public static class TransactionMapper
    {
        /// <summary>
        /// Maps a TransactionCreateDto to a Transaction entity.
        /// Assigns a new GUID and current UTC timestamp.
        /// </summary>
        /// <param name="dto">The data transfer object containing transaction information.</param>
        /// <returns>A Transaction entity with assigned values.</returns>
        /// <exception cref="ArgumentNullException">Thrown when dto is null.</exception>
        public static Transaction ToEntity(TransactionCreateDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "El DTO de transacción no puede ser nulo");
            }

            return new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                Amount = dto.Amount,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Maps a TransactionUpdateDto to an existing Transaction entity.
        /// Only updates the fields provided in the DTO.
        /// </summary>
        /// <param name="existingTransaction">The existing transaction entity to update.</param>
        /// <param name="dto">The data transfer object containing updated transaction information.</param>
        /// <returns>The updated Transaction entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when existingTransaction or dto is null.</exception>
        public static Transaction ToEntity(Transaction existingTransaction, TransactionUpdateDto dto)
        {
            if (existingTransaction == null)
            {
                throw new ArgumentNullException(nameof(existingTransaction), "La transacción existente no puede ser nula");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "El DTO de actualización no puede ser nulo");
            }

            existingTransaction.Amount = dto.Amount;
            existingTransaction.Description = dto.Description;

            return existingTransaction;
        }
    }
}


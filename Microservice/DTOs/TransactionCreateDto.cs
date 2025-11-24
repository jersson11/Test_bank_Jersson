// <copyright file="TransactionCreateDto.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Ms_bank_crud.Validation;

    /// <summary>
    /// Data transfer object for creating a new transaction.
    /// </summary>
    public class TransactionCreateDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the user who owns the transaction.
        /// </summary>
        [Required(ErrorMessage = "El campo 'UserId' es obligatorio.")]
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the amount of the transaction.
        /// Must be greater than zero and have at most 2 decimal places.
        /// </summary>
        [Required(ErrorMessage = "El campo 'Amount' es obligatorio.")]
        [Range(0.01, 999999999.99, ErrorMessage = "El campo 'Amount' debe ser mayor a 0 y menor a 999,999,999.99.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El campo 'Amount' debe ser un número válido con máximo 2 decimales.")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the description of the transaction.
        /// Cannot contain HTML or script code.
        /// </summary>
        [StringLength(255, ErrorMessage = "El campo 'Description' no puede exceder 255 caracteres.")]
        [NoHtml(ErrorMessage = "El campo 'Description' no puede contener código HTML, JavaScript o caracteres peligrosos.")]
        public string? Description { get; set; }
    }
}

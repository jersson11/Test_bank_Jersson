// <copyright file="UserCreateDto.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using Ms_bank_crud.Validation;

    /// <summary>
    /// Data transfer object for creating a new user.
    /// </summary>
    public class UserCreateDto
    {
        /// <summary>
        /// Gets or sets the username for the user.
        /// Must be between 3 and 100 characters and cannot contain HTML or script code.
        /// </summary>
        [Required(ErrorMessage = "El campo 'Username' es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El campo 'Username' debe tener entre 3 y 100 caracteres.")]
        [NoHtml(ErrorMessage = "El campo 'Username' no puede contener código HTML, JavaScript o caracteres peligrosos.")]
        [RegularExpression(@"^[a-zA-Z0-9_\-\.]+$", ErrorMessage = "El campo 'Username' solo puede contener letras, números, guiones, guiones bajos y puntos.")]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the password for the user.
        /// Must be at least 8 characters long and cannot contain HTML or script code.
        /// </summary>
        [Required(ErrorMessage = "El campo 'Password' es obligatorio.")]
        [StringLength(500, MinimumLength = 8, ErrorMessage = "El campo 'Password' debe tener entre 8 y 500 caracteres.")]
        [NoHtml(ErrorMessage = "El campo 'Password' no puede contener código HTML, JavaScript o caracteres peligrosos.")]
        public string Password { get; set; } = string.Empty;
    }
}

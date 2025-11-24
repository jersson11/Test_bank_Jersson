// <copyright file="NoHtmlAttribute.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Validation
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Validates that a string field does not contain HTML tags or script code to prevent XSS attacks.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class NoHtmlAttribute : ValidationAttribute
    {
        // Pattern to detect HTML tags, script tags, and common XSS patterns
        private static readonly Regex HtmlPattern = new Regex(
            @"<[^>]+>|javascript:|on\w+\s*=|&lt;|&gt;|&#x?[0-9a-fA-F]+;",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// Initializes a new instance of the <see cref="NoHtmlAttribute"/> class.
        /// </summary>
        public NoHtmlAttribute()
            : base("El campo no puede contener código HTML, JavaScript o caracteres peligrosos.")
        {
        }

        /// <summary>
        /// Validates the specified value.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>A <see cref="ValidationResult"/> indicating whether the value is valid.</returns>
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var stringValue = value.ToString();
            if (string.IsNullOrWhiteSpace(stringValue))
            {
                return ValidationResult.Success;
            }

            if (HtmlPattern.IsMatch(stringValue))
            {
                var errorMessage = this.FormatErrorMessage(validationContext.DisplayName);
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }
    }
}


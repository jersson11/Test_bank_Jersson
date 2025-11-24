// <copyright file="TransactionController.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Ms_bank_crud.DTOs;
    using Ms_bank_crud.Entities;
    using Ms_bank_crud.Mapping;
    using Ms_bank_crud.Services;

    /// <summary>
    /// Controller for managing transaction operations.
    /// Provides endpoints for creating, reading, updating, and deleting transactions.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService transactionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionController"/> class.
        /// </summary>
        /// <param name="transactionService">The transaction service for business logic operations.</param>
        public TransactionController(ITransactionService transactionService)
        {
            this.transactionService = transactionService;
        }

        /// <summary>
        /// Retrieves all transactions from the system.
        /// </summary>
        /// <remarks>
        /// This endpoint returns a list of all transactions in the system.
        /// Each transaction includes ID, user ID, amount, description, and creation date.
        /// </remarks>
        /// <response code="200">Successfully retrieved the list of transactions.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the list of transactions.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TransactionResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var transactions = await this.transactionService.GetAllAsync();
                var response = new ApiResponse<IEnumerable<TransactionResponseDto>>(transactions, HttpStatusCode.OK);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al obtener transacciones: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Retrieves a transaction by its unique identifier.
        /// </summary>
        /// <remarks>
        /// This endpoint searches for a transaction by its GUID. If the transaction is found,
        /// returns the transaction information. If not found, returns a 404 error.
        /// </remarks>
        /// <param name="id">The unique identifier (GUID) of the transaction.</param>
        /// <response code="200">Transaction found and returned successfully.</response>
        /// <response code="404">Transaction with the specified ID was not found.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the transaction data or error information.</returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<TransactionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var transaction = await this.transactionService.GetByIdAsync(id);

                if (transaction == null)
                {
                    var notFoundResponse = new ApiResponse<object>(
                        new List<string> { $"No existe transacción con id {id}" },
                        HttpStatusCode.NotFound);
                    return this.StatusCode((int)notFoundResponse.StatusCode, notFoundResponse);
                }

                var response = new ApiResponse<TransactionResponseDto>(transaction, HttpStatusCode.OK);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al obtener transacción: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Retrieves all transactions for a specific user.
        /// </summary>
        /// <remarks>
        /// This endpoint returns all transactions associated with a specific user ID.
        /// If the user has no transactions, an empty list is returned.
        /// </remarks>
        /// <param name="userId">The unique identifier (GUID) of the user.</param>
        /// <response code="200">Successfully retrieved the list of transactions for the user.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the list of transactions for the specified user.</returns>
        [HttpGet("user/{userId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TransactionResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            try
            {
                var transactions = await this.transactionService.GetByUserIdAsync(userId);
                var response = new ApiResponse<IEnumerable<TransactionResponseDto>>(transactions, HttpStatusCode.OK);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al obtener transacciones del usuario: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Creates a new transaction in the system.
        /// </summary>
        /// <remarks>
        /// This endpoint creates a new transaction with the provided information (userId, amount, description).
        /// Upon successful creation, returns the created transaction information with a 201 status code.
        /// </remarks>
        /// <param name="dto">The data transfer object containing transaction information.</param>
        /// <response code="201">Transaction created successfully. Returns the created transaction with the generated ID.</response>
        /// <response code="400">Invalid input data. Validation errors are returned.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the created transaction data or error information.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TransactionResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] TransactionCreateDto dto)
        {
            try
            {
                if (dto == null)
                {
                    var badRequestResponse = new ApiResponse<object>(
                        new List<string> { "El objeto de solicitud no puede ser nulo" },
                        HttpStatusCode.BadRequest);
                    return this.StatusCode((int)badRequestResponse.StatusCode, badRequestResponse);
                }

                // Validar automáticamente los atributos de DataAnnotations
                if (!this.ModelState.IsValid)
                {
                    var validationErrors = this.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
                        .ToList();

                    var validationResponse = new ApiResponse<object>(
                        validationErrors,
                        HttpStatusCode.BadRequest);
                    return this.StatusCode((int)validationResponse.StatusCode, validationResponse);
                }

                // Mapear DTO a Entity usando el mapper (asigna Guid.NewGuid() y DateTime.UtcNow)
                var transaction = TransactionMapper.ToEntity(dto);

                // Llamar al service con la Entity
                var created = await this.transactionService.CreateAsync(transaction);
                var response = new ApiResponse<TransactionResponseDto>(created, HttpStatusCode.Created);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al crear transacción: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Updates an existing transaction in the system.
        /// </summary>
        /// <remarks>
        /// This endpoint updates a transaction by its GUID. Only the amount and description can be updated.
        /// If the transaction is not found, returns a 404 error.
        /// </remarks>
        /// <param name="id">The unique identifier (GUID) of the transaction to update.</param>
        /// <param name="dto">The data transfer object containing updated transaction information.</param>
        /// <response code="204">Transaction updated successfully.</response>
        /// <response code="400">Invalid input data. Validation errors are returned.</response>
        /// <response code="404">Transaction with the specified ID was not found.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse with no content on success, or error information on failure.</returns>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] TransactionUpdateDto dto)
        {
            try
            {
                if (dto == null)
                {
                    var badRequestResponse = new ApiResponse<object>(
                        new List<string> { "El objeto de solicitud no puede ser nulo" },
                        HttpStatusCode.BadRequest);
                    return this.StatusCode((int)badRequestResponse.StatusCode, badRequestResponse);
                }

                // Validar automáticamente los atributos de DataAnnotations
                if (!this.ModelState.IsValid)
                {
                    var validationErrors = this.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
                        .ToList();

                    var validationResponse = new ApiResponse<object>(
                        validationErrors,
                        HttpStatusCode.BadRequest);
                    return this.StatusCode((int)validationResponse.StatusCode, validationResponse);
                }

                // Obtener la entidad existente del service
                var existingTransaction = await this.transactionService.GetEntityByIdAsync(id);
                if (existingTransaction == null)
                {
                    var notFoundResponse = new ApiResponse<object>(
                        new List<string> { $"No existe transacción con id {id}" },
                        HttpStatusCode.NotFound);
                    return this.StatusCode((int)notFoundResponse.StatusCode, notFoundResponse);
                }

                // Mapear DTO de actualización a Entity existente usando el mapper
                var updatedTransaction = TransactionMapper.ToEntity(existingTransaction, dto);

                // Llamar al service con la Entity actualizada
                await this.transactionService.UpdateAsync(updatedTransaction);
                var response = new ApiResponse<object>(null, HttpStatusCode.NoContent);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al actualizar transacción: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Deletes a transaction from the system.
        /// </summary>
        /// <remarks>
        /// This endpoint deletes a transaction by its GUID. If the transaction exists, it is deleted
        /// and a 204 No Content response is returned. If the transaction is not found, returns a 404 error.
        /// </remarks>
        /// <param name="id">The unique identifier (GUID) of the transaction to delete.</param>
        /// <response code="204">Transaction deleted successfully.</response>
        /// <response code="404">Transaction with the specified ID was not found.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse with no content on success, or error information on failure.</returns>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var exists = await this.transactionService.GetByIdAsync(id);
                if (exists == null)
                {
                    var notFoundResponse = new ApiResponse<object>(
                        new List<string> { $"No existe transacción con id {id}" },
                        HttpStatusCode.NotFound);
                    return this.StatusCode((int)notFoundResponse.StatusCode, notFoundResponse);
                }

                await this.transactionService.DeleteAsync(id);
                var response = new ApiResponse<object>(null, HttpStatusCode.NoContent);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al eliminar transacción: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }
    }
}

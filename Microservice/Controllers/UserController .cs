// <copyright file="UserController.cs" company="Informatica Documental S.A.S">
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
    /// Controller for managing user operations.
    /// Provides endpoints for creating, reading, and deleting users.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IPasswordHasher passwordHasher;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="userService">The user service for business logic operations.</param>
        /// <param name="passwordHasher">The password hasher service for password encryption.</param>
        public UserController(IUserService userService, IPasswordHasher passwordHasher)
        {
            this.userService = userService;
            this.passwordHasher = passwordHasher;
        }

        /// <summary>
        /// Retrieves all users from the system.
        /// </summary>
        /// <remarks>
        /// This endpoint returns a list of all users registered in the system.
        /// Each user includes their ID, username, and creation date.
        /// </remarks>
        /// <response code="200">Successfully retrieved the list of users.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the list of users.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await this.userService.GetAllAsync();
                var response = new ApiResponse<IEnumerable<UserResponseDto>>(users, HttpStatusCode.OK);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al obtener usuarios: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        /// <remarks>
        /// This endpoint searches for a user by their GUID. If the user is found,
        /// returns the user information. If not found, returns a 404 error.
        /// </remarks>
        /// <param name="id">The unique identifier (GUID) of the user.</param>
        /// <response code="200">User found and returned successfully.</response>
        /// <response code="404">User with the specified ID was not found.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the user data or error information.</returns>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var user = await this.userService.GetByIdAsync(id);

                if (user == null)
                {
                    var notFoundResponse = new ApiResponse<object>(
                        new List<string> { $"No existe usuario con id {id}" },
                        HttpStatusCode.NotFound);
                    return this.StatusCode((int)notFoundResponse.StatusCode, notFoundResponse);
                }

                var response = new ApiResponse<UserResponseDto>(user, HttpStatusCode.OK);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al obtener usuario: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Creates a new user in the system.
        /// </summary>
        /// <remarks>
        /// This endpoint creates a new user with the provided username and password.
        /// The password is automatically hashed before storage. Upon successful creation,
        /// returns the created user information with a 201 status code.
        /// </remarks>
        /// <param name="dto">The data transfer object containing user information (username and password).</param>
        /// <response code="201">User created successfully. Returns the created user with the generated ID.</response>
        /// <response code="400">Invalid input data. Validation errors are returned.</response>
        /// <response code="500">An internal server error occurred.</response>
        /// <returns>An ApiResponse containing the created user data or error information.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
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

                // Generar hash y salt de la contraseña
                this.passwordHasher.CreatePasswordHash(dto.Password, out var hash, out var salt);

                // Mapear DTO a Entity usando el mapper (asigna Guid.NewGuid() y DateTime.UtcNow)
                var user = UserMapper.ToEntity(dto, hash, salt);

                // Llamar al service con la Entity
                var created = await this.userService.CreateAsync(user);
                var response = new ApiResponse<UserResponseDto>(created, HttpStatusCode.Created);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al crear usuario: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }

        /// <summary>
        /// Deletes a user from the system.
        /// </summary>
        /// <remarks>
        /// This endpoint deletes a user by their GUID. If the user exists, it is deleted
        /// and a 204 No Content response is returned. If the user is not found, returns a 404 error.
        /// </remarks>
        /// <param name="id">The unique identifier (GUID) of the user to delete.</param>
        /// <response code="204">User deleted successfully.</response>
        /// <response code="404">User with the specified ID was not found.</response>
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
                var user = await this.userService.GetByIdAsync(id);
                if (user == null)
                {
                    var notFoundResponse = new ApiResponse<object>(
                        new List<string> { $"No existe usuario con id {id}" },
                        HttpStatusCode.NotFound);
                    return this.StatusCode((int)notFoundResponse.StatusCode, notFoundResponse);
                }

                await this.userService.DeleteAsync(id);
                var response = new ApiResponse<object>(null, HttpStatusCode.NoContent);
                return this.StatusCode((int)response.StatusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<object>(
                    new List<string> { $"Error al eliminar usuario: {ex.Message}" },
                    HttpStatusCode.InternalServerError);
                return this.StatusCode((int)errorResponse.StatusCode, errorResponse);
            }
        }
    }
}

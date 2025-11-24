// <copyright file="ApiResponse.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.DTOs
{
    using System.Collections.Generic;
    using System.Net;

    /// <summary>
    /// Represents a standard API response wrapper containing data, HTTP status code, and optional error messages.
    /// </summary>
    /// <typeparam name="T">The type of the data returned in the response.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApiResponse{T}"/> class.
        /// </summary>
        public ApiResponse()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiResponse{T}"/> class with a data payload and optional status code.
        /// </summary>
        /// <param name="data">The data to return in the response.</param>
        /// <param name="statusCode">The HTTP status code to return. Defaults to 200 (OK).</param>
        public ApiResponse(T data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            this.Data = data;
            this.StatusCode = statusCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiResponse{T}"/> class with a list of error messages and a status code.
        /// </summary>
        /// <param name="errors">The list of error messages to include in the response.</param>
        /// <param name="statusCode">The HTTP status code to return. Defaults to 400 (BadRequest).</param>
        public ApiResponse(List<string>? errors, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            this.Errors = errors ?? new List<string>();
            this.StatusCode = statusCode;
        }

        /// <summary>
        /// Gets or sets the data payload returned by the API.
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Gets or sets the list of error messages, if any.
        /// </summary>
        public List<string> Errors { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the HTTP status code for the response.
        /// </summary>
        public HttpStatusCode StatusCode { get; set; }
    }
}

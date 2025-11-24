// <copyright file="BankException.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

namespace Ms_bank_crud.Exceptions
{
    using System.Net;
    using NuGetExceptionInfoDoc.src.Entities;
    using NuGetExceptionInfoDoc.src.Exceptions;
    using NuGetLoggingInfoDoc;

    /// <summary>
    /// Represents the <c>BankException</c> that is thrown
    /// when an error specific to this microservice occurs.
    /// </summary>
    public class BankException : BaseException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BankException"/> class.
        /// </summary>
        /// <param name="message">The error message that describes the error.</param>
        /// <param name="dtoPayload">The payload data related to the exception.</param>
        /// <param name="innerException">The inner exception that caused this exception.</param>
        public BankException(string message, object dtoPayload, Exception innerException)
        : base(
            message,
            new EventLogData<object, object, LogException>
            {
                Action = "BankException",
                Payload = dtoPayload,
                ServiceId = string.Empty,
                SystemId = "Microservices",
                TechnicalDescription = string.Empty,
                Timestamp = DateTime.UtcNow,
                UserId = "MicroserviceSystem",
                Exception = new LogException(innerException, string.Empty, "High"),
                StatusCode = HttpStatusCode.InternalServerError,
            },
            innerException)
        {
        }
    }
}

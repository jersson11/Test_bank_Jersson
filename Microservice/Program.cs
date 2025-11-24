// <copyright file="Program.cs" company="Informatica Documental S.A.S">
// Copyright (c) Informatica Documental S.A.S. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Ms_bank_crud.Persistance;
using Ms_bank_crud.Repositories;
using Ms_bank_crud.Services;
using NuGetExceptionInfoDoc.src.Middleware;

/// <summary>
/// Application entry point for the Ms_bank_crud API.
/// Configures services, middleware, and the request handling pipeline.
/// </summary>
[ExcludeFromCodeCoverage]
public static class Program
{
    /// <summary>
    /// Main entry point of the application.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure CORS policy to allow all origins, methods, and headers.
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        // Add controllers.
        builder.Services.AddControllers();

        // Add Swagger/OpenAPI services.
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Register dependencies.
        builder.Services.AddTransient<IDbConnectionFactory, MultiDatabaseConnectionFactory>();
        builder.Services.AddSingleton<IDatabaseConnection, DatabaseConnection>();

        builder.Services.AddScoped<IDatabaseConnection, DatabaseConnection>();
        builder.Services.AddScoped<IDbHelper, DapperDbHelper>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<ITransactionService, TransactionService>();
        builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
        builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

        var app = builder.Build();

        // Configure middleware for development environment.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger(options =>
            {
                options.SerializeAsV2 = false;
            });
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.yaml", "API v1 (YAML)");
            });
        }

        // Enforce HTTPS redirection (must be early in pipeline).
        app.UseHttpsRedirection();

        // Enable routing.
        app.UseRouting();

        // Enable CORS (must be after UseRouting and before UseAuthorization).
        app.UseCors("AllowAll");

        // Add authorization middleware.
        app.UseAuthorization();

        // Add global exception handling middleware (must be after routing, before MapControllers).
        // This ensures exceptions from controllers are caught and handled properly.
        var ociConfigPath = Environment.GetEnvironmentVariable("OCI_CONFIG_PATH") ?? string.Empty;
        var ociLogGroup = Environment.GetEnvironmentVariable("OCI_LOG_GROUP") ?? string.Empty;
        app.UseMiddleware<ExceptionHandlingMiddleware>(ociConfigPath, ociLogGroup);

        // Map controllers.
        app.MapControllers();

        // Run the application.
        app.Run();
    }
}

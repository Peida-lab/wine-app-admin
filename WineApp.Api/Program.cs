using Microsoft.AspNetCore.Authentication;
using WineApp.Api.Exceptions;
using WineApp.Api.Security;
using WineApp.Application;
using WineApp.Infrastructure;
using WineApp.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Application services
builder.Services.AddApplication();

// Infrastructure services
builder.Services.AddInfrastructure();

// API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// API security
builder.Services.AddSingleton<ApiKeyValidator>();

builder.Services
    .AddAuthentication(ApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName,
        options => { });

builder.Services.AddAuthorization();

// Global exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Initialize database and apply pending migrations
await app.Services.InitializeDatabaseAsync();

// Global exception handling middleware
app.UseExceptionHandler();

// OpenAPI documentation
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Make the API entry point accessible to integration tests
public partial class Program { }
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

var app = builder.Build();

// Initialize database and apply pending migrations
await app.Services.InitializeDatabaseAsync();

// OpenAPI documentation
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
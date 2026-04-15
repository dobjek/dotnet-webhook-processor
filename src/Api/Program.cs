using Api.Extensions;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --- Service registration ---
builder.Services
    .AddApplication()
    .AddInfrastructure();

builder.Services.AddOpenApi();

var app = builder.Build();

// --- Middleware pipeline ---
ApiResultHelper.Configure(app.Environment);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// --- Endpoints ---
app.MapEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithTags("Health")
    .ExcludeFromDescription();

app.Run();

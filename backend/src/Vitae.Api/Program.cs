var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Scaffold-only liveness probe. Domain-facing endpoints (GET /api/profile, etc.)
// are added in Phase 4 (profile-read-api) per openspec/changes/career-context-foundation/tasks.md.
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("GetHealth");

app.Run();

// Exposes the implicit Program class to Vitae.Api.Integration.Tests via WebApplicationFactory<Program>.
public partial class Program { }

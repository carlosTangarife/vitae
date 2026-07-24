using Vitae.Career.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Career read stack: CareerDbContext (lazy, Options-bound connection string) +
// the profile query port/use case backing GET /api/profile. This layer never
// applies migrations — schema provisioning is the ingestion tool's job only.
builder.Services.AddCareerInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Liveness probe — intentionally DB-free so it stays green even when no Career
// connection string is configured (the CareerDbContext is resolved lazily).
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("GetHealth");

// Singleton profile read endpoint: returns the single Career profile as one
// composite ProfileResponse, or a defined 404 when no profile exists.
app.MapGet("/api/profile", async (GetProfileQuery query, CancellationToken cancellationToken) =>
    {
        ProfileResponse? profile = await query.ExecuteAsync(cancellationToken);
        return profile is null ? Results.NotFound() : Results.Ok(profile);
    })
    .WithName("GetProfile")
    .Produces<ProfileResponse>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

app.Run();

// Exposes the implicit Program class to Vitae.Api.Integration.Tests via WebApplicationFactory<Program>.
public partial class Program { }

using Course.Profile.API.Extensions;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiConfigurations(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseApiConfigurations();

if (app.Environment.IsDevelopment())
{
    app.MapSwagger("/openapi/{documentName}.json");
    app.MapScalarApiReference();
}

// Remark. For add migrations in layered app
// - Auto. use the rider menu assistant, right click in startup project  -> EFCore -> Add Migrations (ensure that EntityFrameworkCore.Tools or Design lib is installed in startup project).
// - Manual. run dotnet ef migrations add initial-migration --project Course.Profile.Infrastructure --startup-project Course.Profile.API.

// Remark. For apply last migrations (update database)
// - Manual. Run dotnet ef database update (migration-name) [use for update database with specific migration file by default take last]. 
// - Auto. use the rider menu assistant.
// - Run Time. Get required service and use the migrate async method, optional with the migration name for specific migration.

app.MapGet("/", () => "Hello World!");
app.MapPost("/Login", async ([FromBody] Course.Profile.Domain.Dtos.CreateTokenDto request, Course.Profile.Application.Interfaces.ITokenService tokenService) =>
{
    var token = await tokenService.Create(request);
    return Results.Ok(new { token });
}).WithTags("Auth");

app.Run();
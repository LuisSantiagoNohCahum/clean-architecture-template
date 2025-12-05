// Remark. For add migrations in layered app
// - Auto. use the rider menu assistant, right click in startup project  -> EFCore -> Add Migrations (ensure that EntityFrameworkCore.Tools or Design lib is installed in startup project).
// - Manual. run dotnet ef migrations add initial-migration --project Course.Profile.Infrastructure --startup-project Course.Profile.API.

// Remark. For apply last migrations (update database)
// - Manual. Run dotnet ef database update (migration-name) [use for update database with specific migration file by default take last]. 
// - Auto. use the rider menu assistant.
// - Run Time. Get required service and use the migrate async method, optional with the migration name for specific migration.

// Important. Preserve the migrations files. If you delete this files, the ef core migration tracking dont know which the las changes apply in the database.
// [*] Check left the last migrations file
// [*] In case delte all files, neww clear the EFMigrationHistory table, drop all tables, generate new migration file and run update database
// - See: https://www.reddit.com/r/dotnet/comments/tuyr0q/error_there_is_already_an_object_named_books_in/
// - Search: los archivos de migraciones de ef core no se deben borrar?
// - See: https://stackoverflow.com/questions/56803788/recommended-way-to-clean-old-entity-framework-core-migrations

// Revert Migration
// - Run update database with the older target migration name, wen finish run remove the last migration and create the new migration with the same name, finally apply the last.

// Allow Nulls.
// - For column with allow null values set the '?' in the property and update database (with this aproach dont need enable Nullable in proyect)

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpoints(typeof(Program).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiConfigurations(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

app.UseApiConfigurations();
app.MapEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapSwagger("/openapi/{documentName}.json");
    app.MapScalarApiReference();
}

await app.UpdateDatabase();

app.Run();
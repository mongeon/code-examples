using Fields.Api;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<FieldsDb>("fields");

var app = builder.Build();

app.MapDefaultEndpoints();

// Pour garder l'exemple simple. Dans un vrai projet, utilisez des migrations.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<FieldsDb>().Database.EnsureCreatedAsync();
}

app.MapGet("/fields", async (FieldsDb db) =>
    await db.Fields.OrderBy(f => f.Name).ToListAsync());

app.MapPost("/fields", async (NewField request, FieldsDb db) =>
{
    var field = new Field { Name = request.Name };
    db.Fields.Add(field);

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
    {
        return Results.Conflict();
    }

    return Results.Created($"/fields/{field.Id}", field);
});

app.Run();

public record NewField(string Name);

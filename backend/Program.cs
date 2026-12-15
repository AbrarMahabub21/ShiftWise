using Npgsql;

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


app.MapGet("/api/health/database", async (IConfiguration config) =>
{
    await using var connection = new NpgsqlConnection(
        config.GetConnectionString("DefaultConnection")
    );

    await connection.OpenAsync();

    return Results.Ok(new { database = "connected" });
});



app.Run();



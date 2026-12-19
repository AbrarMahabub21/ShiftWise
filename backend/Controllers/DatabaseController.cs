using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.VisualBasic;
using Npgsql;

namespace ShiftWise.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DatabaseController : ControllerBase
{
    private readonly IConfiguration configuration;
    private readonly IWebHostEnvironment webHostEnvironment;

    public DatabaseController(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
    {
        this.configuration = configuration;
        this.webHostEnvironment = webHostEnvironment;
    }

    [HttpGet]
    [Route("connection")] // https://localhost:5268/api/Database/connection
    public async Task<IActionResult> ConnectionChecker()
    {
        if (!webHostEnvironment.IsDevelopment())
        {
            return NotFound("It has to be in the development environment!");
        }

        var ConnectionString = configuration.GetConnectionString("Defaultconnection");

        if (string.IsNullOrEmpty(ConnectionString))
        {
            return StatusCode(500, "Database configuration missing");
        }

        
        try
        {
            await using var Connection = new NpgsqlConnection(ConnectionString);
            await Connection.OpenAsync();

            await using var command = new NpgsqlCommand("Select 1", Connection);
            var result = await command.ExecuteScalarAsync();
            
            return Ok("Database connected!");
        }
        catch (NpgsqlException)
        {
            return StatusCode(503, "Database isn't available!");
        }        
    }
}



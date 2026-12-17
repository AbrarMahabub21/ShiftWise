using Microsoft.AspNetCore.Mvc;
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
    [Route("connection")]
    public async Task<IActionResult> ConnectionChecker()
    {
        var ConnectionString = configuration.GetConnectionString("DefaultConnection");
        await using var Connection = new NpgsqlConnection(ConnectionString);

        await Connection.OpenAsync();

        return Ok("Database Connected!");
    }
}



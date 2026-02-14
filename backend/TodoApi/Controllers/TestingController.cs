using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

namespace TodoApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TestingController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TestingController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("reset")]
    public async Task<IActionResult> ResetDatabase()
    {
        // Delete and recreate the database to reset it
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.Database.EnsureCreatedAsync();
        return Ok(new { message = "Database has been reset." });
    }

    [HttpDelete("reset")]
    public async Task<IActionResult> Reset()
    {
        _dbContext.Tasks.RemoveRange(_dbContext.Tasks);
        _dbContext.TaskLists.RemoveRange(_dbContext.TaskLists);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}
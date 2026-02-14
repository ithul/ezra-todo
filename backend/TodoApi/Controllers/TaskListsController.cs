using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("tasklists")]
public class TaskListsController : ControllerBase
{
    private readonly ITaskListService _taskListService;

    public TaskListsController(ITaskListService taskListService)
    {
        _taskListService = taskListService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var lists = await _taskListService.GetAllTaskListsAsync();
        return Ok(lists);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var list = await _taskListService.GetTaskListByIdAsync(id);
        return list is null ? NotFound() : Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskListRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var list = await _taskListService.CreateTaskListAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = list.Id }, list);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskListRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var list = await _taskListService.UpdateTaskListAsync(id, request);
        return list is null ? NotFound() : Ok(list);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskListService.DeleteTaskListAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
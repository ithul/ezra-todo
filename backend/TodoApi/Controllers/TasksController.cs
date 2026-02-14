using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("tasklists/{taskListId}/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int taskListId)
    {
        var tasks = await _taskService.GetAllTasksAsync(taskListId);
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int taskListId, int id)
    {
        var task = await _taskService.GetTaskByIdAsync(taskListId, id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int taskListId, [FromBody] CreateTaskRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        // Override whatever taskListId was in the body with the route value
        var scopedRequest = request with { TaskListId = taskListId };
        var task = await _taskService.CreateTaskAsync(scopedRequest);
        return CreatedAtAction(nameof(GetById), new { taskListId, id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int taskListId, int id, [FromBody] UpdateTaskRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var task = await _taskService.UpdateTaskAsync(taskListId, id, request);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int taskListId, int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(taskListId, id);
        return deleted ? NoContent() : NotFound();
    }
}
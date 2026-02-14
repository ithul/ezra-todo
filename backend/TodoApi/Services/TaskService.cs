using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskService> _logger;

    public TaskService(AppDbContext db, ILogger<TaskService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync(int taskListId)
    {
        _logger.LogInformation("Fetching all tasks for list {TaskListId}", taskListId);
        return await _db.Tasks
            .Where(t => t.TaskListId == taskListId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => ToResponse(t))
            .ToListAsync();
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(int taskListId, int id)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.TaskListId == taskListId);
        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        _logger.LogInformation("Creating task '{Title}' in list {TaskListId}",
            request.Title, request.TaskListId);

        var task = new TodoTask
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            TaskListId = request.TaskListId,
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(int taskListId, int id, UpdateTaskRequest request)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.TaskListId == taskListId);

        if (task is null)
        {
            _logger.LogWarning("Task {Id} not found in list {TaskListId}", id, taskListId);
            return null;
        }

        if (request.Title is not null) task.Title = request.Title.Trim();
        if (request.Description is not null) task.Description = request.Description.Trim();
        if (request.IsCompleted is not null) task.IsCompleted = request.IsCompleted.Value;

        await _db.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<bool> DeleteTaskAsync(int taskListId, int id)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.TaskListId == taskListId);

        if (task is null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Deleted task {Id} from list {TaskListId}", id, taskListId);
        return true;
    }

    private static TaskResponse ToResponse(TodoTask task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.IsCompleted,
        task.CreatedAt
    );
}
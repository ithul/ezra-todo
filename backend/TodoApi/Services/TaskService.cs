using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;

namespace TodoApi.Services;

// Alias to avoid collision between System.Threading.Tasks.Task and our Task model
using TaskModel = Models.Task;

public class TaskService : ITaskService
{
    private readonly AppDbContext _dbContext;

    public TaskService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync()
    {
        return await _dbContext.Tasks
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => ToResponse(t))
            .ToListAsync();
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(int id)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        if (task == null) return null;
        return ToResponse(task);
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        var task = new TaskModel
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
        };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        if (task == null) return null;

        if (!string.IsNullOrEmpty(request.Title)) task.Title = request.Title.Trim();
        if (!string.IsNullOrEmpty(request.Description)) task.Description = request.Description.Trim();
        if (request.IsCompleted.HasValue) task.IsCompleted = request.IsCompleted.Value;

        await _dbContext.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        if (task == null) return false;

        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private static TaskResponse ToResponse(TaskModel task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.IsCompleted,
        task.CreatedAt
    );
}
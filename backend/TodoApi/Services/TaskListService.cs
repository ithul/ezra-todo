using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

public class TaskListService : ITaskListService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskListService> _logger;

    public TaskListService(AppDbContext db, ILogger<TaskListService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskListResponse>> GetAllTaskListsAsync()
    {
        _logger.LogInformation("Fetching all task lists");
        return await _db.TaskLists
            .OrderBy(l => l.CreatedAt)
            .Select(l => ToResponse(l))
            .ToListAsync();
    }

    public async Task<TaskListResponse?> GetTaskListByIdAsync(int id)
    {
        var list = await _db.TaskLists
            .Include(l => l.Tasks)
            .FirstOrDefaultAsync(l => l.Id == id);
        return list is null ? null : ToResponse(list);
    }

    public async Task<TaskListResponse> CreateTaskListAsync(CreateTaskListRequest request)
    {
        _logger.LogInformation("Creating task list '{Name}'", request.Name);
        var list = new TaskList
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Color = request.Color,
        };

        _db.TaskLists.Add(list);
        await _db.SaveChangesAsync();
        return ToResponse(list);
    }

    public async Task<TaskListResponse?> UpdateTaskListAsync(int id, UpdateTaskListRequest request)
    {
        var list = await _db.TaskLists
            .Include(l => l.Tasks)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (list is null)
        {
            _logger.LogWarning("Task list {Id} not found", id);
            return null;
        }

        if (request.Name is not null) list.Name = request.Name.Trim();
        if (request.Description is not null) list.Description = request.Description.Trim();
        if (request.Color is not null) list.Color = request.Color;

        await _db.SaveChangesAsync();
        return ToResponse(list);
    }

    public async Task<bool> DeleteTaskListAsync(int id)
    {
        var list = await _db.TaskLists.FindAsync(id);
        if (list is null) return false;

        _db.TaskLists.Remove(list);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Deleted task list {Id}", id);
        return true;
    }

    private static TaskListResponse ToResponse(TaskList list) => new(
        list.Id,
        list.Name,
        list.Description,
        list.Color,
        list.Tasks.Count,
        list.CreatedAt
    );
}
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Services;
using TodoApi.Tests.Helpers;
using Xunit;

using TaskModel = TodoApi.Models.Task;

namespace TodoApi.Tests.Services;

public class TaskServiceTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _dbContext = DbContextFactory.CreateInMemoryDbContext();
        _taskService = new TaskService(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    // GetAllTasksAsync Tests

    [Fact]
    public async Task GetAllTasksAsync_ReturnsEmptyList_WhenNoTasksExist()
    {
        var result = await _taskService.GetAllTasksAsync();
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks_OrderedByCreatedAtDescending()
    {
        var task1 = new TaskModel { Title = "Task 1", CreatedAt = DateTime.UtcNow.AddHours(-2) };
        var task2 = new TaskModel { Title = "Task 2", CreatedAt = DateTime.UtcNow.AddHours(-1) };
        _dbContext.Tasks.AddRange(task1, task2);
        await _dbContext.SaveChangesAsync();

        var result = await _taskService.GetAllTasksAsync();
        Assert.Equal(2, result.Count());
        Assert.Equal("Task 2", result.First().Title); // Newest task should come first
    }

    // GetTaskByIdAsync Tests
    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var result = await _taskService.GetTaskByIdAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsTask_WhenTaskExists()
    {
        var task = new TaskModel { Title = "Test Task" };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync(); 

        var result = await _taskService.GetTaskByIdAsync(task.Id);
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal(task.Title, result.Title);
    }

    // CreateTaskAsync Tests
    [Fact]
    public async Task CreateTaskAsync_CreatesAndReturnsTask()
    {
        var request = new CreateTaskRequest("New Task", "Task description");
        var result = await _taskService.CreateTaskAsync(request);

        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.False(result.IsCompleted);
        Assert.True(result.Id > 0); // Id should be set by the database
        Assert.True(result.CreatedAt <= DateTime.UtcNow); // CreatedAt should be set to current time
    }

    [Fact]
    public async Task CreateTaskAsync_TrimTitleAndDescription()
    {
        var request = new CreateTaskRequest("  New Task  ", "  Task description  ");
        var result = await _taskService.CreateTaskAsync(request);

        Assert.NotNull(result);
        Assert.Equal("New Task", result.Title); // Title should be trimmed
        Assert.Equal("Task description", result.Description); // Description should be trimmed
    }

    [Fact]
    public async Task CreateAsync_PersistsTask_ToDatabase()
    {
        var request = new CreateTaskRequest("Persisted Task", "Should be saved in DB");
        var result = await _taskService.CreateTaskAsync(request);

        var all = await _dbContext.Tasks.ToListAsync();
        Assert.Single(all);
    }

    // UpdateTaskAsync Tests
    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var request = new UpdateTaskRequest("Updated Title", null, null);
        var result = await _taskService.UpdateTaskAsync(999, request);
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesAndReturnsTask()
    {
        var task = new TaskModel { Title = "Original Task", Description = "Original description" };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateTaskRequest("Updated Task", "Updated description", true);
        var result = await _taskService.UpdateTaskAsync(task.Id, request);
        Assert.NotNull(result);
        Assert.Equal("Updated Task", result.Title);
        Assert.Equal("Updated description", result.Description);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public async Task UpdateTaskAsync_TrimTitleAndDescription()
    {
        var task = new TaskModel { Title = "Original Task", Description = "Original description" };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateTaskRequest("  Updated Task  ", "  Updated description  ", null);
        var result = await _taskService.UpdateTaskAsync(task.Id, request);
        Assert.NotNull(result);
        Assert.Equal("Updated Task", result.Title); // Title should be trimmed
        Assert.Equal("Updated description", result.Description); // Description should be trimmed
    }

    [Fact]
    public async Task UpdateAsync_DoesNotChangeTitleOrDescription_WhenTitleOrDescriptionIsNull()
    {
        var task = new TaskModel { Title = "Original Task", Description = "Original description" };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();

        var request = new UpdateTaskRequest(null, null, null);
        var result = await _taskService.UpdateTaskAsync(task.Id, request);
        Assert.NotNull(result);
        Assert.Equal("Original Task", result.Title); // Title should remain unchanged
        Assert.Equal("Original description", result.Description); // Description should remain unchanged
    }

    // DeleteTaskAsync Tests
    [Fact]
    public async Task DeleteTaskAsync_ReturnsFalse_WhenTaskDoesNotExist()
    {        
        var result = await _taskService.DeleteTaskAsync(999);
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTaskAsync_DeletesTaskAndReturnsTrue()
    {        
        var task = new TaskModel { Title = "Task to Delete" };
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();

        var result = await _taskService.DeleteTaskAsync(task.Id);
        Assert.True(result);

        var allTasks = await _dbContext.Tasks.ToListAsync();
        Assert.Empty(allTasks);
    }
}
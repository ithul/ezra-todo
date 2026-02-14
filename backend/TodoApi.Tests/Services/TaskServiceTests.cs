using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Services;
using TodoApi.Tests.Helpers;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace TodoApi.Tests.Services;

public class TaskServiceTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly TaskService _taskService;
    private const int TestListId = 1;

    public TaskServiceTests()
    {
        _dbContext = DbContextFactory.CreateInMemoryDbContext();
        _taskService = new TaskService(_dbContext, NullLogger<TaskService>.Instance);

        // Seed a task list so foreign key constraint is satisfied
        _dbContext.TaskLists.Add(new TodoApi.Models.TaskList
        {
            Id = TestListId,
            Name = "Test List"
        });
        _dbContext.SaveChanges();
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task GetAllTasksAsync_ReturnsEmptyList_WhenNoTasksExist()
    {
        var result = await _taskService.GetAllTasksAsync(TestListId);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllTasksAsync_ReturnsAllTasks_OrderedByCreatedAtDescending()
    {
        await _taskService.CreateTaskAsync(new CreateTaskRequest("First task", null, TestListId));
        await _taskService.CreateTaskAsync(new CreateTaskRequest("Second task", null, TestListId));

        var result = (await _taskService.GetAllTasksAsync(TestListId)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Second task", result[0].Title);
        Assert.Equal("First task", result[1].Title);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var result = await _taskService.GetTaskByIdAsync(TestListId, 999);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsTask_WhenTaskExists()
    {
        var created = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Test Task", null, TestListId));

        var result = await _taskService.GetTaskByIdAsync(TestListId, created.Id);

        Assert.NotNull(result);
        Assert.Equal("Test Task", result.Title);
    }

    [Fact]
    public async Task CreateTaskAsync_CreatesAndReturnsTask()
    {
        var result = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("New Task", "Some description", TestListId));

        Assert.NotNull(result);
        Assert.Equal("New Task", result.Title);
        Assert.Equal("Some description", result.Description);
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public async Task CreateTaskAsync_TrimsTitleAndDescription()
    {
        var result = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("  New Task  ", "  Some description  ", TestListId));

        Assert.Equal("New Task", result.Title);
        Assert.Equal("Some description", result.Description);
    }

    [Fact]
    public async Task CreateTaskAsync_PersistsTask_ToDatabase()
    {
        await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Persisted Task", null, TestListId));

        var all = await _dbContext.Tasks.ToListAsync();
        Assert.Single(all);
    }

    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var result = await _taskService.UpdateTaskAsync(
            TestListId, 999, new UpdateTaskRequest(null, null, null));
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesIsCompleted()
    {
        var created = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Task", null, TestListId));

        var result = await _taskService.UpdateTaskAsync(
            TestListId, created.Id, new UpdateTaskRequest(null, null, true));

        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesTitle()
    {
        var created = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Old title", null, TestListId));

        var result = await _taskService.UpdateTaskAsync(
            TestListId, created.Id, new UpdateTaskRequest("New title", null, null));

        Assert.NotNull(result);
        Assert.Equal("New title", result.Title);
    }

    [Fact]
    public async Task UpdateTaskAsync_DoesNotChangeTitle_WhenTitleIsNull()
    {
        var created = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Original title", null, TestListId));

        var result = await _taskService.UpdateTaskAsync(
            TestListId, created.Id, new UpdateTaskRequest(null, null, true));

        Assert.NotNull(result);
        Assert.Equal("Original title", result.Title);
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsFalse_WhenTaskDoesNotExist()
    {
        var result = await _taskService.DeleteTaskAsync(TestListId, 999);
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsTrueAndRemovesTask()
    {
        var created = await _taskService.CreateTaskAsync(
            new CreateTaskRequest("Task to delete", null, TestListId));

        var result = await _taskService.DeleteTaskAsync(TestListId, created.Id);

        Assert.True(result);
        var all = await _dbContext.Tasks.ToListAsync();
        Assert.Empty(all);
    }
}
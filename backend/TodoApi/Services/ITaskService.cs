using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetAllTasksAsync(int taskListId);
    Task<TaskResponse?> GetTaskByIdAsync(int taskListId, int id);
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskResponse?> UpdateTaskAsync(int taskListId, int id, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(int taskListId, int id);
}
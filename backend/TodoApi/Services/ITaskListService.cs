using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITaskListService
{
    Task<IEnumerable<TaskListResponse>> GetAllTaskListsAsync();
    Task<TaskListResponse?> GetTaskListByIdAsync(int id);
    Task<TaskListResponse> CreateTaskListAsync(CreateTaskListRequest request);
    Task<TaskListResponse?> UpdateTaskListAsync(int id, UpdateTaskListRequest request);
    Task<bool> DeleteTaskListAsync(int id);
}
using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public record CreateTaskRequest(
    [Required, MinLength(1), MaxLength(100)] string Title,
    [MaxLength(500)] string? Description,
    [Required] int TaskListId
);

public record UpdateTaskRequest(
  [MinLength(1), MaxLength(100)] string? Title,
  [MaxLength(500)] string? Description,
  bool? IsCompleted
);

public record TaskResponse(
  int Id,
  string Title,
  string? Description,
  bool IsCompleted,
  DateTime CreatedAt
);

public record CreateTaskListRequest(
    [Required, MinLength(1), MaxLength(100)] string Name,
    [MaxLength(500)] string? Description,
    [MaxLength(7)] string? Color  // hex color e.g. "#1976d2"
);

public record UpdateTaskListRequest(
    [MinLength(1), MaxLength(100)] string? Name,
    [MaxLength(500)] string? Description,
    string? Color
);

public record TaskListResponse(
    int Id,
    string Name,
    string? Description,
    string? Color,
    int TaskCount,
    DateTime CreatedAt
);
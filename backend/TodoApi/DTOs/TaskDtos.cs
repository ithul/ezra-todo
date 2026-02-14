using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public record CreateTaskRequest(
  [Required, MinLength(1), MaxLength(200)] string Title,
  [MaxLength(1000)] string? Description
);

public record UpdateTaskRequest(
  [MinLength(1), MaxLength(200)] string? Title,
  [MaxLength(1000)] string? Description,
  bool? IsCompleted
);

public record TaskResponse(
  int Id,
  string Title,
  string? Description,
  bool IsCompleted,
  DateTime CreatedAt
);
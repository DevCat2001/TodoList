namespace TodoList.Application.Features.Todo.Dtos;

public record TodoItemDto(Guid Id, string Title, string? Description, string Status);

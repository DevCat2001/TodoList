namespace TodoList.Application.Features.Todo.Dtos;

public record TodoTableDto(Guid Id, string Title, string? Description, List<TodoItemDto> Items);
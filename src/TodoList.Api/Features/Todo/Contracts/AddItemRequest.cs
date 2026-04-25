namespace TodoList.Api.Features.Todo.Contracts;

public record AddItemRequest(string Title, string? Description);
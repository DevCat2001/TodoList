using Microsoft.AspNetCore.Mvc;
using TodoList.Api.Features.Todo.Contracts;
using TodoList.Application.Features.Todo.Interfaces;

namespace TodoList.Api.Features.Todo.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TodoController(ITodoService todoService) : ControllerBase
{
    /// <summary>
    /// Recupera una tabella e i relativi item.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTable(Guid id)
    {
        var table = await todoService.GetTableByIdAsync(id);

        if (table is null)
            return NotFound();

        return Ok(table);
    }

    /// <summary>
    /// Crea una nuova tabella (Aggregate Root).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateTable([FromBody] CreateTableRequest request)
    {
        var id = await todoService.CreateTableAsync(request.Title, request.Description);

        // Ritorna 201 Created con l'URL per recuperare la risorsa
        return CreatedAtAction(nameof(GetTable), new { id }, id);
    }

    /// <summary>
    /// Aggiunge un item a una tabella esistente.
    /// </summary>
    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(Guid id, [FromBody] AddItemRequest request)
    {
        try
        {
            await todoService.AddItemToTableAsync(id, request.Title, request.Description);
            return NoContent();
        }
        catch (Exception ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { Message = ex.Message });
        }
    }
}
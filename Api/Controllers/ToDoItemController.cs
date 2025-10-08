using Api.Abstractions;
using Application.Features.ToDoItems.Commands.CreateToDoItem;
using Application.Features.ToDoItems.Commands.DeleteToDoItem.DeleteToDoItemPermanently;
using Application.Features.ToDoItems.Commands.RestoreToDoItem;
using Application.Features.ToDoItems.Commands.ToggleToDoItemStatus;
using Application.Features.ToDoItems.Commands.UpdateToDoItem;
using Application.Features.ToDoItems.DTOs;
using Application.Features.ToDoItems.Queries.GetDeletedToDoItems;
using Application.Features.ToDoItems.Queries.GetToDoItemById;
using Application.Features.ToDoItems.Queries.GetToDoItems;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoItemController : ApiController
    {
        public ToDoItemController(IMediator mediator) : base(mediator)
        {

        }

        [HttpGet("getItem/{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var query = new GetToDoItemByIdQuery(id);
            var result = await Mediator.Send(query);

            return HandleResult(result);
        }
      
        [HttpPost("add-todoItem")]
        public async Task<IActionResult> CreateToDoItemAsync([FromBody] ToDoItemDto todoItemDto)
        {
            var command = new CreateToDoItemCommand(
                todoItemDto.Title,
                todoItemDto.Description,
                todoItemDto.IsCompleted
                );
            var result = await Mediator.Send(command);

            return HandleResult(result);
        }
        [CachedAttribute(60)]
        [HttpGet("get-all-todoItems")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool isCompleted = false
            )
        {
            var query = new GetToDoItemsQuery(
                page,
                pageSize,
                searchTerm,
                isCompleted
                );
            var result = await Mediator.Send(query);

            return HandleResult(result);
        }

        [HttpGet("get-all-deletedTodoItems")]
        public async Task<IActionResult> GetAllDeletedAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool? isCompleted = null
            )
        {
            var query = new GetDeletedToDoItemsQuery(
                page,
                pageSize,
                searchTerm,
                isCompleted
                );
            var result = await Mediator.Send(query);

            return HandleResult(result);
        }

        [HttpPost("update-todoItem/{id}")]
        public async Task<IActionResult> UpdateToDoItem(Guid id, [FromBody] UpdateToDoItemDto todoItemDto)
        {
            var command = new UpdateToDoItemCommand(
                id,
                Title: todoItemDto.Title,
                Description: todoItemDto.Description,
                IsCompleted: todoItemDto.IsCompleted
                );

            var result = await Mediator.Send(command);

            return HandleResult(result);
        }

        [HttpPost("delete-todoItem/{id}")]
        public async Task<IActionResult> DeleteToDoItemPermanently(Guid id, [FromQuery] bool DeletePermanently = false)
        {
            var command = new DeleteToDoItemCommand(id, DeletePermanently);

            var result = await Mediator.Send(command);

            return HandleResult(result);
        }

        [HttpPost("toggle-todoItemStatus/{id}")]
        public async Task<IActionResult> ToggleToDoItemStatus(Guid id)
        {
            var command = new ToggleToDoItemStatusCommand(id);

            var result = await Mediator.Send(command);

            return HandleResult(result);
        }

        [HttpPost("restore-todoItem/{id}")]
        public async Task<IActionResult> RestoreToDoItemStatus(Guid id)
        {
            var command = new RestoreToDoItemCommand(id);

            var result = await Mediator.Send(command);

            return HandleResult(result);
        }

    }
}

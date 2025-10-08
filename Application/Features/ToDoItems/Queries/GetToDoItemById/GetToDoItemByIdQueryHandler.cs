using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Queries.GetToDoItemById
{
    public sealed class GetToDoItemByIdQueryHandler : IQueryHandler<GetToDoItemByIdQuery, ToDoResponseDto>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public GetToDoItemByIdQueryHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Result<ToDoResponseDto>> Handle(GetToDoItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _todoRepository.GetByIdAsync(request.Id, cancellationToken);

            if(item is null)
            {
                return Result.Failure<ToDoResponseDto>(Error.NotFound("Item not found"));
            }
            var todoItemDto = new ToDoResponseDto(
                item.Id,
                item.Title,
                item.Description,
                item.IsCompleted,
                item.CreatedOnUtc,
                item.ModifiedOnUtc,
                item.IsDeleted,
                item.DeletedAtUtc,
                item.RestoredAtUtc
                );

            return Result.Success(todoItemDto);
        }
    }
}

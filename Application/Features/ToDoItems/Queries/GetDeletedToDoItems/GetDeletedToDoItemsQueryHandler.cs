using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;
using Application.Specifications;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Queries.GetDeletedToDoItems
{
    public sealed class GetDeletedToDoItemsQueryHandler
        : IPaginateQueryHandler<GetDeletedToDoItemsQuery, ToDoResponseDto>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public GetDeletedToDoItemsQueryHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Pagination<ToDoResponseDto>> Handle(GetDeletedToDoItemsQuery request, 
            CancellationToken cancellationToken)
        {
            var specifications = new GetDeletedToDoItemsSpecifications(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.IsCompleted
                );

            var (itemQuery, totalCount) = await _todoRepository.GetWithSpecAsync(specifications, cancellationToken);

            var deletedItems = itemQuery.ToList();

            var deletedItemsDtos = deletedItems.Select(x => new ToDoResponseDto(
                x.Id,
                x.Title,
                x.Description,
                x.IsCompleted,
                x.CreatedOnUtc,
                x.ModifiedOnUtc,
                x.IsDeleted,
                x.DeletedAtUtc,
                x.RestoredAtUtc
                )).ToList();


            return Pagination<ToDoResponseDto>.Success(request.Page, request.PageSize, totalCount, deletedItemsDtos);
        }
    }
}

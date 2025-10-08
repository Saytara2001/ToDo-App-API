using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;
using Application.Specifications;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Queries.GetToDoItems
{
    public sealed class GetToDoItemsQueryHandler
        : IPaginateQueryHandler<GetToDoItemsQuery, ToDoResponseDto>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public GetToDoItemsQueryHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public async Task<Pagination<ToDoResponseDto>> Handle(GetToDoItemsQuery request, CancellationToken cancellationToken)
        {
            var specifications = new GetToDoItemsSpecifications(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.IsCompleted);

            var (itemsQeury, totalCount) = await _todoRepository.GetWithSpecAsync(specifications, cancellationToken);

            var items = itemsQeury.ToList();

            var itemsDtos = items.Select(x => new ToDoResponseDto(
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

            return Pagination<ToDoResponseDto>.Success(request.Page, request.PageSize, totalCount, itemsDtos);
        }
    }
}

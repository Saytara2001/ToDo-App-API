using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;

namespace Application.Features.ToDoItems.Queries.GetToDoItems
{
    public sealed record GetToDoItemsQuery(
        int Page = 1,
        int PageSize = 10,
        string? SearchTerm = null,
        bool IsCompleted = false
        )
        : IPaginateQuery<ToDoResponseDto>;

}

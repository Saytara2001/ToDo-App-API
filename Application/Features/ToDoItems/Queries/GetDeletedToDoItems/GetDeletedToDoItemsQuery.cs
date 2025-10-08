using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;

namespace Application.Features.ToDoItems.Queries.GetDeletedToDoItems
{
    public sealed record GetDeletedToDoItemsQuery(
        int Page = 1,
        int PageSize = 10,
        string? SearchTerm = null,
        bool? IsCompleted = null
        ) 
        : IPaginateQuery<ToDoResponseDto>;
}

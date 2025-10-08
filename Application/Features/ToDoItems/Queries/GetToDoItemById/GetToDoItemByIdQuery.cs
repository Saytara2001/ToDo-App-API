using Application.Abbstractions.Messaging;
using Application.Features.ToDoItems.DTOs;

namespace Application.Features.ToDoItems.Queries.GetToDoItemById
{
    public sealed record GetToDoItemByIdQuery (Guid Id) : IQuery<ToDoResponseDto>;
}

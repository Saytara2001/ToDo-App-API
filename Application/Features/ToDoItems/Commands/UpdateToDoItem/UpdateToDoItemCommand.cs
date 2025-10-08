using Application.Abbstractions.Messaging;

namespace Application.Features.ToDoItems.Commands.UpdateToDoItem
{
    public sealed record UpdateToDoItemCommand(
        Guid Id,
        string? Title,
        string? Description,
        bool? IsCompleted) : ICommand;
}

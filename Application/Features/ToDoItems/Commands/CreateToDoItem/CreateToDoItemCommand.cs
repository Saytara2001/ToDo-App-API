using Application.Abbstractions.Messaging;

namespace Application.Features.ToDoItems.Commands.CreateToDoItem
{
    public sealed record CreateToDoItemCommand(
        string Title,
        string? Description,
        bool IsCompleted) : ICommand;
}

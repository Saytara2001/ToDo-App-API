using Application.Abbstractions.Messaging;

namespace Application.Features.ToDoItems.Commands.RestoreToDoItem
{
    public sealed record RestoreToDoItemCommand(Guid Id) : ICommand;
}

using Application.Abbstractions.Messaging;

namespace Application.Features.ToDoItems.Commands.ToggleToDoItemStatus
{
    public sealed record ToggleToDoItemStatusCommand(Guid Id) : ICommand;
    
}

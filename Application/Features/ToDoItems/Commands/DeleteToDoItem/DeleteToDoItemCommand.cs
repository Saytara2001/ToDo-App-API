using Application.Abbstractions.Messaging;

namespace Application.Features.ToDoItems.Commands.DeleteToDoItem.DeleteToDoItemPermanently
{
    public sealed record DeleteToDoItemCommand(Guid Id, bool DeletePermanently) : ICommand;
}

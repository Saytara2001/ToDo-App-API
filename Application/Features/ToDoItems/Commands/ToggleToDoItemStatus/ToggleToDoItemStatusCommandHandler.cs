using Application.Abbstractions.Messaging;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Commands.ToggleToDoItemStatus
{
    public sealed class ToggleToDoItemStatusCommandHandler : ICommandHandler<ToggleToDoItemStatusCommand>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public ToggleToDoItemStatusCommandHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Result> Handle(ToggleToDoItemStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _todoRepository.GetByIdAsync(request.Id);

            if(item is null)
            {
                return Result.Failure(Error.NotFound("Item not found"));
            }

            item.ToggleItemStatus();

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }

}

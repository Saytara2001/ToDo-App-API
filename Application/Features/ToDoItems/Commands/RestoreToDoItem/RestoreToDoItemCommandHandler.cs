using Application.Abbstractions.Messaging;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Commands.RestoreToDoItem
{
    public sealed class RestoreToDoItemCommandHandler : ICommandHandler<RestoreToDoItemCommand>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public RestoreToDoItemCommandHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Result> Handle(RestoreToDoItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _todoRepository.GetByIdAsync(request.Id);

            if (item is null)
            {
                Result.Failure(Error.NotFound("Item not found"));
            }

            item.Restore();

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

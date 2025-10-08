using Application.Abbstractions.Messaging;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;


namespace Application.Features.ToDoItems.Commands.DeleteToDoItem.DeleteToDoItemPermanently
{
    public sealed class DeleteToDoItemCommandHandler : ICommandHandler<DeleteToDoItemCommand>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public DeleteToDoItemCommandHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Result> Handle(DeleteToDoItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _todoRepository.GetByIdAsync(request.Id);

            if (item is null)
            {
                return Result.Failure(Error.NotFound("Item not Found"));
            }

            if (request.DeletePermanently)
            {
                item.HardDelete();
            }
            else
            {
                item.SoftDelete();
            }

            await _todoRepository.SaveChangesAsync();

            return Result.Success();
        }
    }
}

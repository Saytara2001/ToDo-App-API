using Application.Abbstractions.Messaging;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;

namespace Application.Features.ToDoItems.Commands.UpdateToDoItem
{
    public sealed class UpdateToDoItemCommandHandler : ICommandHandler<UpdateToDoItemCommand>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;

        public UpdateToDoItemCommandHandler(IGenericRepository<TodoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }
        public async Task<Result> Handle(UpdateToDoItemCommand request, CancellationToken cancellationToken)
        {
            var item = await _todoRepository.GetByIdAsync(request.Id);

            if (item is null)
            {
                return Result.Failure(Error.NotFound("Item not found"));
            }

            // Update the Todo Item

            if (!string.IsNullOrEmpty(request.Title))
               item.SetTitle(request.Title);

            if (!string.IsNullOrEmpty(request.Description))
                item.SetDescription(request.Description);

            if (request.IsCompleted is not null)
            {
                if(request.IsCompleted.Value)
                {
                    item.MarkAsCompleted();
                }else
                {
                    item.MarkAsNotCompleted();
                }
            }

            await _todoRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

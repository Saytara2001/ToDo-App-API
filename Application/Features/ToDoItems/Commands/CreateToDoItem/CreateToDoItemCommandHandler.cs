using Application.Abbstractions.Messaging;
using Domain.Entities;
using Domain.Repositories;
using Domain.Shared;


namespace Application.Features.ToDoItems.Commands.CreateToDoItem
{
    public sealed class CreateToDoItemCommandHandler :
        ICommandHandler<CreateToDoItemCommand>
    {
        private readonly IGenericRepository<TodoItem> _todoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateToDoItemCommandHandler(
            IGenericRepository<TodoItem> todoRepository,
            IUnitOfWork unitOfWork
            )
        {
            _todoRepository = todoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateToDoItemCommand request, CancellationToken cancellationToken)
        {
            var toDoItem = TodoItem.CreateTodoItem
                (request.Title,
                request.Description,
                request.IsCompleted);

            await _todoRepository.AddAsync(toDoItem, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return Result.Success(toDoItem);
        }
    }
}

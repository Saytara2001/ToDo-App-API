
namespace Application.Features.ToDoItems.DTOs
{
    public sealed record ToDoItemDto(
        string Title,
        string? Description,
        bool IsCompleted);
}

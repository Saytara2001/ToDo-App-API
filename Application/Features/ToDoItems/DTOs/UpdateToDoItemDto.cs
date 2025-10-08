
namespace Application.Features.ToDoItems.DTOs
{
    public sealed record UpdateToDoItemDto(string? Title, string? Description, bool? IsCompleted);
}

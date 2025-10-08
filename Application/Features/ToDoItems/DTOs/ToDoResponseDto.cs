
namespace Application.Features.ToDoItems.DTOs
{
    public sealed record ToDoResponseDto(
        Guid Id,
        string? Title,
        string? Description,
        bool? IsCompleted,
        DateTime? CreatedOnUtc,
        DateTime? ModifiedOnUtc,
        bool? IsDeleted,
        DateTime? DeletedAtUtc,
        DateTime? RestoredAtUtc
        );
}

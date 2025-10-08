namespace Application.Features.Auth.DTOs
{
    public record UserProfileDto(
        Guid Id,
        string FullName,
        string Email,
        Dictionary<string, object> AdditionalInfo);
}

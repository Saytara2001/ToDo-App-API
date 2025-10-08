namespace Application.Features.Auth.DTOs.Register;

public sealed record RegisterRequestDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? ProfileImageUrl
    );

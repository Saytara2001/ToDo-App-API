namespace Application.Features.Auth.DTOs.Register;

public sealed record RegisterResponseDto(
    string Token, UserProfileDto Profile
    );


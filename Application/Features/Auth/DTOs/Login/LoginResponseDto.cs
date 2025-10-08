namespace Application.Features.Auth.DTOs.Login;

public record LoginResponseDto(string Token, UserProfileDto Profile);

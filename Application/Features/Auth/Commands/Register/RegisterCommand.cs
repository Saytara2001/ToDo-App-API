using Application.Abbstractions.Messaging;
using Application.Features.Auth.DTOs.Login;
using Application.Features.Auth.DTOs.Register;

namespace Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? ProfileImageUrl
    ) : ICommand<RegisterResponseDto>;

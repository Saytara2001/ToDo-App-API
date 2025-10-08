using Application.Abbstractions.Messaging;
using Application.Features.Auth.DTOs.Login;

namespace Application.Features.Auth.Commands.Login
{
    public sealed record LoginCommand(string Email, string Password) 
        : ICommand<LoginResponseDto>;

}

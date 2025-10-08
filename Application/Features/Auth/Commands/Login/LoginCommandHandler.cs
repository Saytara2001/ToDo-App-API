using Application.Abbstractions.Messaging;
using Application.Abbstractions.Services;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.DTOs.Login;
using Domain.Entities;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResponseDto>
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(UserManager<User> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }
    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .OfType<User>()
            .Where(u => u.Email == request.Email.ToLowerInvariant() && u.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
            return Result.Failure<LoginResponseDto>(Error.NotFound("Invalid Email or Password"));

        var result = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!result)
            return Result.Failure<LoginResponseDto>(Error.NotFound("Invalid Email or Password"));

        user.RecordLogin();
        await _userManager.UpdateAsync(user);

        var token = await _jwtService.GenerateToken(user);

        var additionalInfo = new Dictionary<string, object>();

        var profile = new UserProfileDto(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            additionalInfo);

        var response = new LoginResponseDto(token, profile);

        return Result.Success(response);
    }
}

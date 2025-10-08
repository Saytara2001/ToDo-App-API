using Application.Abbstractions.Messaging;
using Application.Abbstractions.Services;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.DTOs.Login;
using Application.Features.Auth.DTOs.Register;
using Domain.Entities;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, RegisterResponseDto>
{
    private readonly UserManager<User> _userManager;
    private readonly IJwtService _jwtService;

    public RegisterCommandHandler(UserManager<User> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }
    public async Task<Result<RegisterResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (CheckEmailExists(request.Email).Result) 
            return Result.Failure<RegisterResponseDto>(Error.Unauthorized("Email aleardy exists"));

        var user = User.create(request.FirstName, request.LastName, request.Email);

        if(!string.IsNullOrEmpty(request.ProfileImageUrl))
            user.SetProfileImage(request.ProfileImageUrl);

        user.Activate();

        var result = await _userManager.CreateAsync(user, request.Password);

        if(!result.Succeeded)
            return Result.Failure<RegisterResponseDto>(Error.BadRequest("Can't Create account"));

        var token = await _jwtService.GenerateToken(user);

        var additionalInfo = new Dictionary<string, object>();

        var profile = new UserProfileDto(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            additionalInfo);

        var response = new RegisterResponseDto(token, profile);

        return Result.Success(response);
    }


    private async Task<bool> CheckEmailExists(string email)
    {
        return await _userManager.FindByEmailAsync(email) != null;
    }
}

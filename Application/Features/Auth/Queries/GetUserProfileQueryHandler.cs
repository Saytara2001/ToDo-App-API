using Application.Abbstractions.Messaging;
using Application.Features.Auth.DTOs;
using Domain.Entities;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Queries
{
    public class GetUserProfileQueryHandler : IQueryHandler<GetUserProfileQuery, UserProfileDto>
    {
        private readonly UserManager<User> _userManager;

        public GetUserProfileQueryHandler(UserManager<User> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result<UserProfileDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users
                .Where(u => u.Id == request.UserId && u.IsActive)
                    .FirstOrDefaultAsync();
                
            if (user == null)
            {
                return Result.Failure<UserProfileDto>(Error.NotFound("User not found"));
            }

            var additionalInfo = new Dictionary<string, object>();

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);
            additionalInfo["roles"] = roles;

            var profile = new UserProfileDto(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                additionalInfo);

            return Result.Success(profile);
        }
    }
}

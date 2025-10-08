using Application.Abbstractions.Messaging;
using Application.Features.Auth.DTOs;

namespace Application.Features.Auth.Queries
{
    public sealed record GetUserProfileQuery(Guid UserId) : IQuery<UserProfileDto>;
}

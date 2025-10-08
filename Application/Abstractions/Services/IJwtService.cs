using Domain.Entities;

namespace Application.Abbstractions.Services
{
    public interface IJwtService
    {
        Task<string> GenerateToken(User user);
        Guid? GetUserIdFromToken(string token);
        bool ValidateToken(string token);
    }
}

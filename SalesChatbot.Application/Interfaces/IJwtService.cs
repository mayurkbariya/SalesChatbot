using SalesChatbot.Domain.Entities;

namespace SalesChatbot.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}

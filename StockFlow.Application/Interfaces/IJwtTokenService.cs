namespace StockFlow.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        Guid userId,
        string email,
        string name,
        string role,
        IDictionary<string, string>? extraClaims = null);
}


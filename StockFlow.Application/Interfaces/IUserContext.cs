using System.Security.Claims;

namespace StockFlow.Application.Interfaces;

public interface IUserContext
{
    Guid? UserId { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
    ClaimsPrincipal? Principal { get; }
}


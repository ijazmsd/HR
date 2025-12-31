using HR.Core.Entities;
using HR.Shared.Response.Auth;
using System.Security.Claims;

namespace HR.Core.Interface.Services
{
    public interface IJwtService
    {
        Task<AuthResponse> GenerateTokenAsync(User user);
        Task<EmployeeInformation> ExtractUserNameFromTokenAsync(string Token);

        ClaimsIdentity GenerateClaimsIdentity(User user, string role);

        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);

        string GenerateRefreshToken();

    }
}

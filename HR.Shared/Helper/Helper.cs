using Microsoft.AspNetCore.Http;

namespace HR.Shared.Helper
{
    public static class Helper
    {
        public static string? GetIPAddress(HttpContext httpContext)
        {
            return httpContext?.Connection?.RemoteIpAddress?.ToString();
        }

    }
}

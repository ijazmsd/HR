using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace HR.API.Middlewares
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtMiddleware> _localLogger;

        public JwtMiddleware(RequestDelegate next,
            IConfiguration configuration,
            ILogger<JwtMiddleware> localLogger)
        {
            _next = next;
            _configuration = configuration;
            _localLogger = localLogger;
        }

        public async Task Invoke(HttpContext context)
        {
            var requestDomain = context?.Request.Headers["Origin"].ToString();
            var origins = _configuration["AllowedOrigins"];
            var allowedOrigins = new List<string>();

            if (origins == null)
            {
                _localLogger.LogInformation("Allowed origins configuration is null, please update appsettings.");
            }
            else
            {
                origins = $"{origins},";
                allowedOrigins = origins.Split(',').ToList();
            }

            if (allowedOrigins.Any(x => x.Trim() == requestDomain || string.IsNullOrEmpty(requestDomain)))
            {
                var token = context.Request.Headers["Authorization"].ToString();

                if (string.IsNullOrEmpty(token))
                {
                    token = context.Request.Cookies["AuthToken"];
                }

                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            token = token.Substring(7);
                        }

                        // Extract the username from the token without decrypting
                        var tokenHandler = new JwtSecurityTokenHandler();
                        var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                        if (jwtToken != null)
                        {
                            // Attempt to retrieve the username from various common claims
                            var usernameClaim = jwtToken.Claims.FirstOrDefault(c =>
                                c.Type == JwtRegisteredClaimNames.Sub ||
                                c.Type == JwtRegisteredClaimNames.Email ||
                                c.Type == JwtRegisteredClaimNames.Name ||
                                c.Type == "username" ||
                                c.Type == "unique_name");

                            var username = usernameClaim?.Value;

                            _localLogger.LogInformation($"Token belongs to user: {username}");
                            context.Items["Username"] = username;
                        }
                    }
                    catch (Exception ex)
                    {
                        _localLogger.LogError(ex, "Error occurred while reading the token.");
                        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        await context.Response.WriteAsync("Invalid token.");
                        return;
                    }
                }

                await _next(context);
            }
            else
            {
                _localLogger.LogInformation("Request origin didn't match any allowed origin.");
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                context.Response.ContentType = "application/json";
                var response = JsonConvert.SerializeObject(
                    new
                    {
                        isSuccess = false,
                        statusCode = HttpStatusCode.Forbidden,
                        message = "You are not allowed to make requests to this API"
                    });
                await context.Response.WriteAsync(response);
            }
        }
    }

}


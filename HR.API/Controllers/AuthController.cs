using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Core.Interface.Services;
using HR.Shared.Enum;
using HR.Shared.Request.Auth;
using HR.Shared.Request.Token;
using HR.Shared.Response.Auth;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace HR.API.Controllers
{
    public class AuthController : ApiBaseController
    {

        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IEmailMessageRepository _emailMessageRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthController(
            IUserRepository userRepository,
            IJwtService jwtService,
           IEmailService emailService,
           IEmailMessageRepository emailMessageRepository,
            IHttpClientFactory httpClientFactory,
              IConfiguration configuration,
               IHttpContextAccessor httpContextAccessor
            )
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _emailService = emailService;
            _emailMessageRepository = emailMessageRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;

        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            try
            {
                var user = await _userRepository.GetByUsernameAsync(request.Username);
                if (user != null)
                {
                    if (user.Password == request.Password)
                    {
                        var response = await _jwtService.GenerateTokenAsync(user);
                        if (response != null)
                        {
                            user.AccessToken = response.AccessToken;
                            await _userRepository.UpdateAsync(user);
                            return Ok(new SharedResponse(true, 200, "Success", response));
                        }
                        return Ok(new SharedResponse(false, 500, "Failed to generate token."));
                    }
                    return Ok(new SharedResponse(false, 400, "Invalid Password."));
                }
                return Ok(new SharedResponse(false, 400, "Invalid Username."));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("GetToken")]
        [HttpOptions]
        public async Task<IActionResult> GetToken([FromBody] TokenRequest request)
        {
            try
            {
                var user = await _userRepository.GetByUsernameAsync(request.Username);
                if (user != null)
                {
                    if (!string.IsNullOrEmpty(user.AccessToken))
                    {
                        var role = await _userRepository.GetRoleAsync((int)user.RoleId);
                        var response = await _jwtService.GenerateTokenAsync(user);
                        var employeeInfo = new EmployeeInformation
                        {
                            UserID = user.Id,
                            FirstName = user.FirstName ?? "",
                            LastName = user.LastName ?? "",
                            Email = user.Email ?? "",
                            Phone = user.PhoneNumber ?? "",
                            Username = user.Username ?? "",
                            ImageUrl = user.ImageUrl ?? "",
                            RoleName = role
                        };

                        var authResponse = new AuthResponse
                        {
                            AccessToken = response.AccessToken,
                            RefreshToken = user.RefreshToken ?? "",
                            UserInformation = employeeInfo
                        };
                        return Ok(new SharedResponse(true, 200, "Success", authResponse));
                    }
                    else
                    {
                        return Ok(new SharedResponse(false, 400, "Failed to generate token.", null));
                    }

                }
                return Ok(new SharedResponse(false, 400, "Invalid Username."));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("GetProfile")]
        public async Task<IActionResult> GetProfile([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (!string.IsNullOrEmpty(request.Token))
                {
                    var response = await _jwtService.ExtractUserNameFromTokenAsync(request.Token);
                    return Ok(new SharedResponse(true, 200, "Success", response));

                }
                return Ok(new SharedResponse(false, 400, "Invalid Username."));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var principal = _jwtService.GetPrincipalFromExpiredToken(request.Token);
                if (principal == null)
                {
                    return BadRequest(new SharedResponse(false, 400, "Invalid token", null));
                }

                var result = int.TryParse(principal.Identity?.Name, out int userId);
                if (!result)
                {
                    return BadRequest(new SharedResponse(false, 400, "Invalid user ID", null));
                }

                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return BadRequest(new SharedResponse(false, 400, "User not found", null));
                }

                if (user.RefreshToken != request.RefreshToken)
                {
                    return BadRequest(new SharedResponse(false, 400, "Invalid refresh token", null));
                }

                // Null if  the expired token in the user table
                user.AccessToken = null;
                await _userRepository.UpdateAsync(user);

                var response = await _jwtService.GenerateTokenAsync(user);
                if (response != null)
                {
                    user.AccessToken = response.AccessToken;
                    await _userRepository.UpdateAsync(user);
                    return Ok(new SharedResponse(true, 200, "Token refreshed successfully", response));
                }

                return BadRequest(new SharedResponse(false, 500, "Failed to generate new token", null));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new SharedResponse(false, 500, ex.Message, null));
            }
        }

        [AllowAnonymous]
        [HttpPost("ActivateAccount")]
        public async Task<IActionResult> ActivateAccount(int userID)
        {
            User user = await _userRepository.GetUserById(userID);

            if (user.UserStatus == (int)UserStatus.Active)
            {
                return Ok(new SharedResponse(false, 400, "The Link for account activation has Expired. Please Login"));
            }

            // Generate a random password
            string generatedPassword = GenerateRandomPassword(user.Username);

            user.Password = generatedPassword;

            user.UserStatus = (int)UserStatus.Active;
            await _userRepository.UpdateAsync(user);

            EmailMessage emailMessage = await _emailMessageRepository.GetByIdAsync((int)EmailType.ForgetPassword);
            EmailModel email = new EmailModel()
            {
                Receiver = user.Email,
                Subject = emailMessage.Subject,
                Body = emailMessage.HtmlBody.Replace("{Password}", user.Password)
            };
            var response = _emailService.SendMail(email);

            return Ok(new SharedResponse(true, 200, "Success", response));
        }

        private string GenerateRandomPassword(string username)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            StringBuilder result = new StringBuilder(username);
            int additionalLength = 8; // Length of random characters to add
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] uintBuffer = new byte[sizeof(uint)];
                while (additionalLength-- > 0)
                {
                    rng.GetBytes(uintBuffer);
                    uint num = BitConverter.ToUInt32(uintBuffer, 0);
                    result.Append(validChars[(int)(num % (uint)validChars.Length)]);
                }
            }
            return result.ToString();
        }

        [AllowAnonymous]
        [HttpGet("Logout")]
        public async Task<IActionResult> Logout()
        {
            var user = await _userRepository.GetUserById(UserId);
            if (user != null)
            {
                user.RefreshToken = null;
                user.AccessToken = null;
                await _userRepository.UpdateAsync(user);
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            return Ok(new SharedResponse(false, 400, "User Not Found"));

        }

        [AllowAnonymous]
        [HttpPost("ValidateToken")]
        public async Task<IActionResult> ValidateToken([FromBody] TokenRequest tokenRequest)
        {
            var user = await _userRepository.GetByUsernameAsync(tokenRequest.Username);
            if (user != null)
            {
                if (!string.IsNullOrEmpty(user.AccessToken))
                {
                    var role = await _userRepository.GetRoleAsync((int)user.RoleId);
                    var response = await _jwtService.GenerateTokenAsync(user);
                    var employeeInfo = new EmployeeInformation
                    {
                        UserID = user.Id,
                        FirstName = user.FirstName ?? "",
                        LastName = user.LastName ?? "",
                        Email = user.Email ?? "",
                        Phone = user.PhoneNumber ?? "",
                        Username = user.Username ?? "",
                        ImageUrl = user.ImageUrl ?? "",
                        RoleName = role
                    };

                    var authResponse = new AuthResponse
                    {
                        AccessToken = response.AccessToken,
                        RefreshToken = user.RefreshToken ?? "",
                        UserInformation = employeeInfo
                    };

                    return Ok(new SharedResponse(true, 200, "Success", authResponse));
                }
                else
                {
                    return Ok(new SharedResponse(false, 400, "Token Not Exist"));
                }
            }

            return Ok(new SharedResponse(false, 400, "Invalid User"));
        }

        [AllowAnonymous]
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromForm] string UserEmail)
        {
            User ExistingUser = await _userRepository.GetUserByEmail(UserEmail);
            EmailMessage emailMessage = await _emailMessageRepository.GetByIdAsync((int)EmailType.ForgetPassword);
            EmailModel email = new EmailModel()
            {
                Receiver = UserEmail,
                Subject = emailMessage.Subject,
                Body = emailMessage.HtmlBody.Replace("{Password}", ExistingUser.Password)
            };
            _emailService.SendMail(email);

            return Ok(new SharedResponse(true, 200, "Success", null));
        }
    }
}

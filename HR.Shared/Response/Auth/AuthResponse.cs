namespace HR.Shared.Response.Auth
{
    public class AuthResponse
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public string? ExpiresAt { get; set; }
        public EmployeeInformation? UserInformation { get; set; }
    }

    public class EmployeeInformation
    {
        public long UserID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? RoleName { get; set; }
        public string? ImageUrl { get; set; }
    }
}

namespace HR.Shared.Response.User
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string UserId { get; set; }
        public int? RoleId { get; set; }
        public string Password { get; set; }
        public string Position { get; set; }
        public int? UserStatus { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? LanguageId { get; set; }
        public string Role { get; set; }
        public string ImageUrl { get; set; }
        public string ProfileCoverImageUrl { get; set; }
    }
}

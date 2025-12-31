using Microsoft.AspNetCore.Http;

namespace HR.Shared.Request.User
{
    public class UserRequest
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public int? LanguageId { get; set; }
        public IFormFile? Image { get; set; }
        public string? ImageUrl { get; set; }
        public string? ProfileCoverImageUrl { get; set; }
        public string? UserId { get; set; }
        public int? DepartmentId { get; set; }
        public int? RoleId { get; set; }
        public string? Position { get; set; }
    }
}

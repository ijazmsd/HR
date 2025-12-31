namespace HR.Shared.Response.SecurityUser
{
    public class SecurityUserResponse
    {
        public int Id { get; set; }
        public required string CurrentPassword { get; set; }
        public required string NewPassword { get; set; }
        public required List<SecurityQuestionResponse> Questions { get; set; }
    }
}

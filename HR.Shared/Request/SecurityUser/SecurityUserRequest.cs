using HR.Shared.Response;

namespace HR.Shared.Request.SecurityUser
{
    public class SecurityUserRequest
    {
        public int Id { get; set; }

        public required string CurrentPassword { get; set; }

        public required string NewPassword { get; set; }

        public required List<SecurityQuestionResponse>? Questions { get; set; }

    }
}

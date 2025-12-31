namespace HR.Shared.Response.UsersSecurityQuestion
{
    public class UserSecurityQuestionResponse
    {
        
        public int? UserId { get; set; }
 
        public int? Status { get; set; }
        public required List<SecurityQuestionResponse> Questions { get; set; }

    }
}

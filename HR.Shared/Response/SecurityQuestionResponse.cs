namespace HR.Shared.Response
{
    public class SecurityQuestionResponse
    {
        public int QuestionId { get; set; }
        public required string? Question { get; set; }
        public required string? Answer { get; set; }
    }
}

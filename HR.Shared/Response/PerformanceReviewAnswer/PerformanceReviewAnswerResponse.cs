namespace HR.Shared.Response.PerformanceReviewAnswer
{
    public class PerformanceReviewAnswerResponse
    {
        public long PerformanceReviewEmployeeID { get; set; }
        public long PerformanceReviewQuestionID { get; set; }
        public required string Answer { get; set; }
    }
}

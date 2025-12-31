namespace HR.Shared.Request.PerformanceReviewQuestion
{
    public class PerformanceReviewQuestionRequest
    {
        public long PerformanceReviewID { get; set; }
        public required string Question { get; set; }
    }
}

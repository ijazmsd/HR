namespace HR.Shared.Response.PerformanceReview
{
    public class PerformanceReviewResponse
    {
        public long PerformanceReviewID { get; set; }
        public  string? ReviewName { get; set; }
        public  int? ReviewerId { get; set; }
        public  string? Reviewers { get; set; }
        public DateTime BeginOn { get; set; }
        public DateTime? DueTo { get; set; }
        public int Status { get; set; }
    }
}

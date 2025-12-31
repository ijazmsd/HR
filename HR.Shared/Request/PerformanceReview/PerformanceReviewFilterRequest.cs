namespace HR.Shared.Request.PerformanceReview
{
    public class PerformanceReviewFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public string? EmployeeName { get; set; }
    }
}

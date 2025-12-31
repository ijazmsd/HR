namespace HR.Shared.Request.PerformanceReviewEmployee
{
    public class PerformanceReviewEmployeeRequest
    {
        public long PerformanceReviewID { get; set; }
        public required long EmployeeID { get; set; }
        public string? TeamLeadComments { get; set; }
        public string? EmployeeComments { get; set; }
        public string? HRComments { get; set; }
    }
}

namespace HR.Shared.Response.PerformanceReviewEmployee
{
    public class PerformanceReviewEmployeeResponse
    {
        public long PerformanceReviewID { get; set; }
        public long EmployeeID { get; set; }
        public string? TeamLeadComments { get; set; }
        public string? EmployeeComments { get; set; }
        public string? HRComments { get; set; }
    }
}

namespace HR.Shared.Request.PerformanceReview
{
    public class PerformanceReviewRequest
    {
        public long ID { get; set; }
        public required string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long PerformanceReviewTypeID { get; set; }
        public List<string>? Question { get; set; }
        public List<long>? SelectedEmployeeId { get; set; }
    }
}

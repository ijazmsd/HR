using HR.Shared.Response.PerformanceReviewAnswer;
using HR.Shared.Response.PerformanceReviewEmployee;
using HR.Shared.Response.PerformanceReviewQuestion;

namespace HR.Shared.Response.PerformanceReview
{
    public class PerformanceReviewDetailsResponse
    {
        public long PerformanceReviewID { get; set; }
        public  string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long PerformanceReviewTypeID { get; set; }
        public int Status { get; set; }
        public string? EmployeeName { get; set; }
        public List<PerformanceReviewQuestionResponse>? Questions { get; set; }
        public List<PerformanceReviewAnswerResponse>? PerformanceReviewAnswer { get; set; }
        public List<PerformanceReviewEmployeeResponse>? PerformanceReviewEmployee { get; set; }
    }
}

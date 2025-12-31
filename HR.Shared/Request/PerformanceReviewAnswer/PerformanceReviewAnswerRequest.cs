
namespace HR.Shared.Request.PerformanceReviewAnswer
{
    public class PerformanceReviewAnswerRequest
    {

        public long PerformanceReviewEmployeeID { get; set; }
        public long PerformanceReviewQuestionID { get; set; }
        public List<string>? Answer { get; set; }
    }
}

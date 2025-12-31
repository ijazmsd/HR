using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IPerformanceReviewAnswerRepository : IAsyncRepository<PerformanceReviewAnswer>
    {
        Task<PerformanceReviewAnswer> GetAnswerByQuestionAndEmployeeId(long QuestionId, long EmployeeId);
    }
}

using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IPerformanceReviewQuestionRepository : IAsyncRepository<PerformanceReviewQuestion>
    {
        Task<PerformanceReviewQuestion> GetQuestionByPerformanceReviewId(long performanceReviewId);
        Task<List<PerformanceReviewQuestion>> GetQuestionListByPerformanceReviewId(long performanceReviewId);
    }
}

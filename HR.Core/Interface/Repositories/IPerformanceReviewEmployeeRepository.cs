using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IPerformanceReviewEmployeeRepository : IAsyncRepository<PerformanceReviewEmployee>
    {
        Task<PerformanceReviewEmployee> GetByPerformanceReviewId(long performanceReviewId);
        Task<PerformanceReviewEmployee> GetByPerformanceReviewEmployeeId(long EmployeeId);
    }
}

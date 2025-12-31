using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.PerformanceReview;
using HR.Shared.Response.PerformanceReview;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IPerformanceReviewRepository : IAsyncRepository<PerformanceReview>
    {
        Task <PaginationResponse> GetAll(int UserId, PerformanceReviewFilterRequest performanceReviewFilterRequest);
        Task <PerformanceReviewDetailsResponse> GetDetailById(long employeeId);
        Task <PerformanceReviewDetailsResponse> GetDetailByEmployeeId(long employeeId);
    }
}

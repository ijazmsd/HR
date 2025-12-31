using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.FeatureApproval;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IFeatureApprovalRepository : IAsyncRepository<FeaturesApprovals>
    {
        Task<PaginationResponse> GetAll(int UserId, FeatureApprovalFilterRequest?  featureApprovalFilterRequest);
        Task<FeaturesApprovals> GetApprovalById(int Id);
        Task<int> DeleteApprovalsByModule(string Module);
    }
}

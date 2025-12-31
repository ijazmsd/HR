using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Feature;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IFeatureRepository : IAsyncRepository<Features>
    {
        Task<PaginationResponse> GetAll(FeatureFilterRequest featureFilterRequest, int UserId);
        Task<Features> GetFeatureById(int Id);
        Task<Features> GetFeatureForDropdDownList(int UserId);
        Task<IReadOnlyList<Features>> ListApprovalFeatuesByModule(string Module, bool IsApprovals = false);
    }
}

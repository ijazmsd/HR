using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.FeaturePermission;
using HR.Shared.Response.FeaturePermission;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IFeaturePermissionRepository : IAsyncRepository<FeaturesPermissions>
    {
        //Task<PaginationResponse> GetAll(int UserId, FeaturePermissionFilterRequest? featurePermissionFilterRequest);
        Task<FeaturePermissionResponse> GetPermissionsByModule(string Module);
        Task<FeaturesPermissions> GetPermissionById(int Id);
        Task<int> DeletePermissionsByModule(string Module);
    }
}

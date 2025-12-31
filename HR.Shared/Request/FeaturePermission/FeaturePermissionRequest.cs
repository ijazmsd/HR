using HR.Shared.Response.FeaturePermission;
using System.Data;

namespace HR.Shared.Request.FeaturePermission
{
    public class FeaturePermissionRequest
    {
        public string? Module { get; set; }
        public List<FeaturesPermission>? Features { get; set; }
        public List<RolePermission>? Roles { get; set; }
    }
    //public class FeaturePermissionRequestD
    //{
    //    public string? Module { get; set; }
    //    public List<FeaturesPermission>? Features { get; set; }
    //    public List<RolePermission>? Roles { get; set; }

    //}
}

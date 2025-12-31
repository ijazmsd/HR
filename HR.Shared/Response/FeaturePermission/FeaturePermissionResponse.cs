using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace HR.Shared.Response.FeaturePermission
{
    public class FeaturePermissionResponse
    {
        public string? Module { get; set; }
        public List<FeaturesPermission>? Features { get; set; }
    }
    public class RolePermission
    {
        public int RoleId { get; set; }
        public bool IsChecked { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }

        public int? RoleStatus { get; set; }

        public int? SeverityLevel { get; set; }
    }
    public class FeaturesPermission
    {
        public int Id { get; set; }
        public int FeatureId { get; set; }
        public string? Name { get; set; }

        public string? Module { get; set; }

        public bool? IsCommon { get; set; }

        public int? SortOrder { get; set; }

        public int? Status { get; set; }
        public List<RolePermission>? Roles { get; set; }
    }
}

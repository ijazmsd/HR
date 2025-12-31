namespace HR.Shared.Request.Feature
{
    public class FeatureRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Module { get; set; }
        public bool? IsCommon { get; set; }
        public int? SortOrder { get; set; }
        public int? Status { get; set; }
    }
    public class RoleDTO
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class FeaturePermissionDTO
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public List<RolePermissionDTO>? RolePermissions { get; set; }
    }

    public class RolePermissionDTO
    {
        public int RoleId { get; set; }
        public bool IsAssigned { get; set; }
    }

}

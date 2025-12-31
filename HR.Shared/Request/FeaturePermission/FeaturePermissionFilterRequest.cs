namespace HR.Shared.Request.FeaturePermission
{
    public class FeaturePermissionFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }
    }
}

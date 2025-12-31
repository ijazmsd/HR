namespace HR.Shared.Request.FeatureApproval
{
    public class FeatureApprovalFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }
    }
}

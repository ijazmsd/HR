namespace HR.Shared.Response.FeatureApproval
{
    public class FeatureApprovalResponse
    {
        public int Id { get; set; }
        public string? FeatureName { get; set; }
        public string? RoleName { get; set; }
        public int? Status { get; set; }
        public DateTime? AssignmentDate { get; set; }
        public string? RequestedByName { get; set; }
        public DateTime? RequestedDate { get; set; }
        public string? Description { get; set; }
        public int? InitiallyChangedBy { get; set; }
        public string? ChangeByName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public string? EntityType { get; set; }

    }
}

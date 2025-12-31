namespace HR.Shared.Request.FeatureApproval
{
    public class FeatureApprovalRequest
    {
        public int Id { get; set; }
        public int? RoleId { get; set; }
        public int? FeautureId { get; set; }
        public int? DepartmentId { get; set; }
        public int? Status { get; set; }
        public DateTime? AssignmentDate { get; set; }
        public string? Module { get; set; }
        public int? RequestedBy { get; set; }
        public DateTime? RequestedDate { get; set; }
        public string? Description { get; set; }
        public int? InitiallyChangedBy { get; set; }
        public int? EntityId { get; set; }
        public string? EntityType { get; set; }
        public Dictionary<string, bool>? RolePermissions { get; set; }
    }
}

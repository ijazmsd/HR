namespace HR.Shared.Request.ApprovalCycleManager
{
    public class ApprovalCycleManagerRequest
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? DepartmentId { get; set; }

        public string? Module { get; set; }

        public int? Status { get; set; }

        public int? RoleId { get; set; }

        public required int FeatureId { get; set; }
    }
}

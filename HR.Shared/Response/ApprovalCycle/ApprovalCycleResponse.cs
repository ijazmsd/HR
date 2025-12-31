namespace HR.Shared.Response.ApprovalCycle
{
    public class ApprovalCycleResponse
    {
        public int Id { get; set; }
        public int? DepartmentId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? FeatureId { get; set; }
        public int? Status { get; set; }
        public string? DepartmentName { get; set; }
        public string? Username { get; set; }
        public string? Feature { get; set; }
        public string? Role { get; set; }
        public string? ImageUrl { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public int TotalMembers { get; set; }
    }
}

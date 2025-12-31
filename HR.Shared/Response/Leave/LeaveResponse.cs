namespace HR.Shared.Response.Leave
{
    public class LeaveResponse
    {
        public long Id { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveType { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string? Reason { get; set; }
        public int Status { get; set; } = 1;//Pinding
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Comments { get; set; }
    }
}

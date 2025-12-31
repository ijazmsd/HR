namespace HR.Shared.Request.Leave
{
    public class EmployeeLeaveRequest
    {
        public long Id { get; set; }
        public int EmployeeId { get; set; }
        public long LeaveTypeId { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string? Reason { get; set; }
    }
}

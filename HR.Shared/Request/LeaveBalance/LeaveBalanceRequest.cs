namespace HR.Shared.Request.LeaveBalance
{
    public class LeaveBalanceRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int Year { get; set; }
        public int TotalDays { get; set; }
        public int? RemainingDays { get; set; }
    }
}

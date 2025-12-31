

namespace HR.Shared.Request.Payroll
{
    public class PayrollFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public int ModuleId { get; set; }
        public string? EmployeeName { get; set; }
        public int? RollId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}

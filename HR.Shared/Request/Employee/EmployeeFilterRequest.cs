namespace HR.Shared.Request.Employee
{
    public class EmployeeFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public bool Status { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }
        public bool? IsActive { get; set; }

    }
}

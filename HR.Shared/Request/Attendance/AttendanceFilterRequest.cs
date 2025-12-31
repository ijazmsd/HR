
namespace HR.Shared.Request.Attendance
{
    public class AttendanceFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}

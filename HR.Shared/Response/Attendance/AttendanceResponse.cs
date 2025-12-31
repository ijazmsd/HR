
namespace HR.Shared.Response.Attendance
{
    public class AttendanceResponse
    {
        public long ID { get; set; }
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int AttendanceStatus { get; set; }
        public DateTime? ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
    }
}

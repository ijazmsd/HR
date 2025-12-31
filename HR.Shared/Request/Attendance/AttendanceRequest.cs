
namespace HR.Shared.Request.Attendance
{
    public class AttendanceRequest
    {
        public int EmployeeID { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ClockIn { get; set; }
        public DateTime? ClockOut { get; set; }
        public int AttendanceStatus { get; set; }
    }
}

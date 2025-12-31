using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Attendance", Schema = "hr")]
    public class Attendance : BaseEntity
    {
        public int EmployeeID { get; set; }

        public DateTime Date { get; set; }

        public DateTime? ClockIn { get; set; }

        public DateTime? ClockOut { get; set; }

        public int AttendanceStatus { get; set; }

    }
}

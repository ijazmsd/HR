using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("LeaveBalance",Schema ="hr")]
    public class LeaveBalance:BaseEntity
    {
        public int EmployeeId { get; set; }
        public long LeaveTypeId { get; set; }
        public int Year  { get; set; }
        public int TotalDays { get; set; }
        public int RemainingDays { get; set; }
    }
}

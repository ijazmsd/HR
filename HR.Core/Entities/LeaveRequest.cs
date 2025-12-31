using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("LeaveRequest", Schema = "hr")]
    public class LeaveRequest: BaseEntity
    {
        public int EmployeeId { get; set; }
        public long LeaveTypeId { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string? Reason { get; set; }
        public int Status { get; set; } = 1;//Pinding
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Comments { get; set; }
    }
}

using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("ApprovalLeaveWorkflow", Schema ="hr")]
    public class ApprovalLeaveWorkflow:BaseEntity
    {
       
        public int LeaveRequestId { get; set; }
        public int ApproverId { get; set; }
        public int ApprovalStatus { get; set; }
        public string? Comments { get; set; }
    }
}

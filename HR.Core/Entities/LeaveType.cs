using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("LeaveType",Schema ="hr")]
    public class LeaveType: BaseEntity
    {
        public string LeaveName { get; set; }
        public string? LeaveDescription { get; set; }
        public int MaxDaysPerYear { get; set; }
    }
}

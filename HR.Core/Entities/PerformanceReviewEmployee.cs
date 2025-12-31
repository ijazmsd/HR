using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PerformanceReviewEmployee", Schema = "hr")]
    public class PerformanceReviewEmployee : BaseEntity
    {
        public long PerformanceReviewID { get; set; }

        public long EmployeeID { get; set; }

        public string? TeamLeadComments { get; set; }

        public string? EmployeeComments { get; set; }

        public string? HRComments { get; set; }

    }
}
    
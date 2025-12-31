using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PerformanceReviewQuestion", Schema = "hr")]
    public class PerformanceReviewQuestion : BaseEntity
    {
        public long PerformanceReviewID { get; set; }

        public required string Question { get; set; }

    }
}

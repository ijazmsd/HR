using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PerformanceReview", Schema = "hr")]
    public class PerformanceReview : BaseEntity
    {
        public required string Name { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long PerformanceReviewTypeID { get; set; }

        public int Status { get; set; }

    }
}

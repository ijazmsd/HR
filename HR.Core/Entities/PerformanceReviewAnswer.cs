using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PerformanceReviewAnswer", Schema = "hr")]
    public class PerformanceReviewAnswer : BaseEntity
    {
        public long PerformanceReviewEmployeeID { get; set; }

        public long PerformanceReviewQuestionID { get; set; }

        public required string Answer { get; set; }

    }
}

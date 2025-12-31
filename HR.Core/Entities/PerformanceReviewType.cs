using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PerformanceReviewType", Schema = "hr")]
    public class PerformanceReviewType : BaseEntity
    {
        public required string Name { get; set; }

    }
}

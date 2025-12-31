using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("PayrollDetail", Schema = "hr")]
    public class PayrollDetail : BaseEntity
    {
        public long PayrollID { get; set; }

        public int EmployeeID { get; set; }

        public decimal Salary { get; set; }

    }
}

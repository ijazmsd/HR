using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Payroll", Schema = "hr")]
    public class Payroll : BaseEntity
    {
        public required string PayrollName { get; set; }

        public DateTime PaymentDate { get; set; }

    }
}

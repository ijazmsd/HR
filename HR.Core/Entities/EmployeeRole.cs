using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HR.Core.Entities.Base;

namespace HR.Core.Entities
{
    [Table("EmployeeRole", Schema = "hr")]
    public class EmployeeRole : BaseEntity
    {
        [StringLength(256)]
        public string? Name { get; set; }

        public required bool IsActive { get; set; }

    }
}

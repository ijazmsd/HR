using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("TeamEmployee", Schema = "hr")]
    public class TeamEmployee : BaseEntity
    {
        public int TeamID { get; set; }

        public int EmployeeID { get; set; }

        public bool IsActive { get; set; } = true;

    }
}

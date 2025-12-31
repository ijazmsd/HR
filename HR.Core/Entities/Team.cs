using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Team", Schema = "hr")]
    public class Team : BaseEntity
    {
        public required string Name { get; set; }

        public required int ShiftID { get; set; }

        public long TeamLeadID { get; set; }

        public required bool IsActive { get; set; }

    }
}

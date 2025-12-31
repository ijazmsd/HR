using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Shift", Schema = "hr")]
    public class Shift : BaseEntity
    {
        public required string Name { get; set; }

        public required DateTime StartTime { get; set; }

        public required DateTime EndTime { get; set; }

    }
}

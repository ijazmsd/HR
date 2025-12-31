using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("TicketComment", Schema = "hr")]
    public class TicketComment : BaseEntity
    {
        public long TicketID { get; set; }

        public required string Comments { get; set; }

    }
}

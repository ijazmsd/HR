using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Ticket", Schema = "hr")]
    public class Ticket : BaseEntity
    {
        public required string Title { get; set; }

        public required string Description { get; set; }

        public required string Priority { get; set; }

        public int TicketStatus { get; set; }

        public int AssigneeID { get; set; }

    }
}

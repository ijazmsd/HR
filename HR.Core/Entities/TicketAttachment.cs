using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("TicketAttachment", Schema = "hr")]
    public class TicketAttachment : BaseEntity
    {
        public long TicketID { get; set; }

        public required string Attachment { get; set; }

    }
}

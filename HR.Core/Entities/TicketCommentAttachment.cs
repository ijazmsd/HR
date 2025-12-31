using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("TicketCommentAttachment", Schema = "hr")]
    public class TicketCommentAttachment : BaseEntity
    {
        public long TicketCommentID { get; set; }

        public required string Attachment { get; set; }

    }
}

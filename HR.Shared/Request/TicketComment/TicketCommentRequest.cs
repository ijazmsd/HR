
namespace HR.Shared.Request.TicketComment
{
    public class TicketCommentRequest
    {
        public long ID { get; set; }
        public long TicketID { get; set; }
        public required string Comments { get; set; }
        public List<string>? Attachment { get; set; }
    }
}

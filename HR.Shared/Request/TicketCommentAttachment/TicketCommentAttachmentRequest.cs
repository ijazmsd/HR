namespace HR.Shared.Request.TicketCommentAttachment
{
    public class TicketCommentAttachmentRequest
    {
        public long ID { get; set; }
        public long TicketCommentID { get; set; }
        public required string Attachment { get; set; }
    }
}

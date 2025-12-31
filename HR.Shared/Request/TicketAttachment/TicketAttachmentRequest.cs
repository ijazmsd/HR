namespace HR.Shared.Request.TicketAttachment
{
    public class TicketAttachmentRequest
    {
        public long ID { get; set; }
        public long TicketID { get; set; }
        public required string Attachment { get; set; }
    }
}

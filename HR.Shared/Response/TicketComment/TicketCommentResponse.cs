namespace HR.Shared.Response.TicketComment
{
    public class TicketCommentResponse
    {
        public  string? Comments { get; set; }
        public  string? Attachment { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? CreatedByName { get; set; }
    }
}

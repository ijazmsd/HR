namespace HR.Shared.Response.Ticket
{
    public class TicketDetailResponse
    {
        public int? TicketStatus { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public  string? Priority { get; set; }
        public  string? Description { get; set; }
        public  string? Attachment { get; set; }
    }
}

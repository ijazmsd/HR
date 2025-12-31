
namespace HR.Shared.Response.Ticket
{
    public class TicketResponse
    {
        public long? TicketId { get; set; }
        public  string? Subject { get; set; }
        public string? AssignedName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastReplay { get; set; }
        public  string? Priority { get; set; }
        public int? TicketStatus { get; set; }
    }
}

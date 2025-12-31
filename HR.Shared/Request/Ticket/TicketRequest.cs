
namespace HR.Shared.Request.Ticket
{
    public class TicketRequest
    {
        public long ID { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Priority { get; set; }
        public int TicketStatus { get; set; }
        public int AssigneeID { get; set; }
        public List<string>? Attachment { get; set; }
        public List<int> SelectedFollowerID { get; set; }
    }
}

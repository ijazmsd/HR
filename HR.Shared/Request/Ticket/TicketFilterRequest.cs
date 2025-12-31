namespace HR.Shared.Request.Ticket
{
    public class TicketFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public string? EmployeeName { get; set; }
        public string? Priority { get; set; }
        public int? TicketStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}

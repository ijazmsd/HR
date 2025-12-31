namespace HR.Shared.Request.Leave
{
    public class LeaveFilterRequest
    {
        public DateTime? RequestFrom { get; set; }
        public DateTime? RequestTo { get; set; }
        public long? RequestTypeId { get; set; }
        public int? PageSize { get; set; }
        public int? PageNumber { get; set; }
    }
}


namespace HR.Shared.Request.Announcement
{
    public class AccouncementFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public bool Status { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }

    }
}

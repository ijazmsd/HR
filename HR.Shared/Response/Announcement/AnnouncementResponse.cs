
namespace HR.Shared.Response.Announcement
{
    public class AnnouncementResponse
    {
        public long ID { get; set; }
        public string? TeamName { get; set; }
        public  string? Title { get; set; }
        public  string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long? TeamID { get; set; } = 0;
    }

}

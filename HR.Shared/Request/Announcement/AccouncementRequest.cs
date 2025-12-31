
namespace HR.Shared.Request.Announcement
{
    public class AccouncementRequest
    {
        public long ID { get; set; }
        public required string Title { get; set; }

        public required string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long TeamID { get; set; } = 0;
    }

}

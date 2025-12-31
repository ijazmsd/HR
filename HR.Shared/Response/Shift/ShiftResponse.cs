
namespace HR.Shared.Response.Shift
{
    public class ShiftResponse
    {
        public long ID { get; set; }
        public required string Name { get; set; }

        public required DateTime StartTime { get; set; }

        public required DateTime EndTime { get; set; }
        public string TimePeriod { get { return $"{StartTime} - {EndTime}"; } }
    }

}

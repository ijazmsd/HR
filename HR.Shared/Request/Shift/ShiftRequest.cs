namespace HR.Shared.Request.Shift
{
    public class ShiftRequest
    {
        public long ID { get; set; }

        public required string Name { get; set; }

        public required DateTime StartTime { get; set; }

        public required DateTime EndTime { get; set; }

    }
}

namespace HR.Shared.Request.Notification
{
    public class NotificationRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ShortDesc { get; set; }
        public string? Module { get; set; }
        public bool? Enabled { get; set; }
    }
}

namespace HR.Shared.Response.Team
{
    public class TeamEmployeeResponse
    {
     
        public int TeamLeadID { get; set; }
        public int? TeamId { get; set; }
        public string? TeamLeadName { get; set; }
        public string? TeamName { get; set; }
        public string? ShiftName { get; set; }
        public int? ShiftId { get; set; }
        public DateTime? ShifStartTime { get; set; }
        public DateTime? ShifEndTime { get; set; }
    }
}

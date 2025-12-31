namespace HR.Shared.Response.TeamEmployee
{
    public class TeamEmployeeDetailResponse
    {
        public long? TeamID { get; set; }
        public string? TeamName { get; set; }
        public long? TeamLeadID { get; set; }
        public string? ShiftName { get; set; }
        public long? ShiftID { get; set; }
        public List<TeamEmployeeListResponse>? TeamEmployeeList { get; set; }    
    }
}

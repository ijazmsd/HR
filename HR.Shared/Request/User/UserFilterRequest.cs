namespace HR.Shared.Request.User
{
    public class UserFilterRequest
    {
        public int? PageSize { get; set; } = 10;
        public int? PageNumber { get; set; }
        public int ModuleId { get; set; }
        public string? Search { get; set; }
        public int? IsActive { get; set; }
    }
}

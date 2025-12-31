namespace HR.Shared.Request.Department
{
    public class DepartmentRequest
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int DepartmentManagerId { get; set; }
        public string? WelcomeMessage { get; set; }
        
    }
}

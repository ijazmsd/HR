
using HR.Shared.Response.Team;

namespace HR.Shared.Response.Employee
{
    public class EmployeeResponse
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? GenderId { get; set; }
        public string? Email { get; set; }
        public DateTime? DateofBirth { get; set; }
        public DateTime? JoinedDate { get; set; }
        public string? MartialStatus { get; set; }
        public int? NationalityId { get; set; }
        public string? Phone { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? NationalId { get; set; }
        public string? JobTitle { get; set; }
        public int? EmploymentTypeId { get; set; }
        public string? Eductaion { get; set; }
        public int? DepartmentId { get; set; }
        public int? ManagerId { get; set; }
        public string? EmployeeId { get; set; }
        public string? WorkEmail { get; set; }
        public string? WorkExtension { get; set; }
        public string? Position { get; set; }
        public string? Region { get; set; }
        public bool? IsActive { get; set; }
        public int? SalaryTypeId { get; set; }
        public DateTime? EndofProbation { get; set; }
        public string? EmployeePhoto { get; set; }
        public int? ModuleId { get; set; }
        public string? EmployeeType { get; set; }
        public string? DepartmentName { get; set; }
        public string? NationalityName { get; set; }
        public string? GenderName { get; set; }
        public string? TeamName { get; set; }
        public int? TeamId { get; set; }
        public int? TeamLeadID { get; set; }
        public string? ShiftName { get; set; }
        public int? ShiftId { get; set; }
        public DateTime? ShifStartTime { get; set; }
        public DateTime? ShifEndTime { get; set; }
        public int RoleId { get; set; }
    }
}

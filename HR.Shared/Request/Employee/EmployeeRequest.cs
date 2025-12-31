using Microsoft.AspNetCore.Http;

namespace HR.Shared.Request.Employee
{
    public class EmployeeRequest
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required int GenderId { get; set; }
        public required string Email { get; set; }
        public DateTime? DateofBirth { get; set; }
        public required DateTime JoinedDate { get; set; }
        public string? MartialStatus { get; set; }
        public required int NationalityId { get; set; }
        public string? Phone { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? NationalId { get; set; }
        public string? JobTitle { get; set; }
        public int EmploymentTypeId { get; set; }
        public string? Eductaion { get; set; }
        public required int DepartmentId { get; set; }
        public int? ManagerId { get; set; }
        public string? EmployeeId { get; set; }
        public string? WorkEmail { get; set; }
        public string? WorkExtension { get; set; }
        public required string Position { get; set; }
        public string? Region { get; set; }
        public bool IsActive { get; set; } = true;
        public string? EmployeePhoto { get; set; }
        public int? ModuleId { get; set; }
        public required DateTime EndofProbation { get; set; }
        public required int RoleId { get; set; }

    }
}

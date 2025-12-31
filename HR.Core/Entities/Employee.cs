using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Employee")]
    public partial class Employee
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Column("GenderID")]
        public int? GenderId { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateofBirth { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? JoinedDate { get; set; }

        [StringLength(100)]
        public string? MartialStatus { get; set; }

        [Column("NationalityID")]
        public int? NationalityId { get; set; }

        [StringLength(100)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? EmergencyContact { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Column("NationalID")]
        [StringLength(100)]
        public string? NationalId { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        [Column("EmploymentTypeID")]
        public int? EmploymentTypeId { get; set; }

        [StringLength(100)]
        public string? Eductaion { get; set; }

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [Column("ManagerID")]
        public int? ManagerId { get; set; }

        [Column("EmployeeID")]
        [StringLength(100)]
        public string? EmployeeId { get; set; }

        [StringLength(100)]
        public string? WorkEmail { get; set; }

        [StringLength(100)]
        public string? WorkExtension { get; set; }

        public int? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedDate { get; set; }

        public bool? IsDeleted { get; set; }

        public int? DeletedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }

        [StringLength(100)]
        public string? EmployeePhoto { get; set; }

        public int? ModuleId { get; set; }

        public string? Position { get; set; }

        public string? Region { get; set; }

        public bool IsActive { get; set; }

        public DateTime? EndofProbation { get; set; }

        public int? RoleId { get; set; }

    }

}

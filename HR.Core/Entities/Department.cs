using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Departments")]
    public partial class Department 
    {

        [Key]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Name { get; set; }

        public int? DepartmentManagerId { get; set; }

        [StringLength(500)]
        public string? WelcomeMessage { get; set; }

        public int? Status { get; set; }

        public int? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public bool? IsDeleted { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }
    }
}

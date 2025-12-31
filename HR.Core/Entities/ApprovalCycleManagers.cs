using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("ApprovalCycleManagers")]
    public class ApprovalCycleManagers
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? DepartmentId { get; set; }

        [StringLength(200)]
        public string? Module { get; set; }

        public int? Status { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? DeletedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? RoleId { get; set; }

        public int? FeatureId { get; set; }

    }
}

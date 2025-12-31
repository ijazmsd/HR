using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("FeaturesApprovals")]
    public class FeaturesApprovals
    {
        [Key]
        public int Id { get; set; }

        public int? RoleId { get; set; }

        public int? FeautureId { get; set; }

        public int? Status { get; set; }

        public DateTime? AssignmentDate { get; set; }

        public int? CreatedBy { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

        [StringLength(50)]
        public string? Module { get; set; }

        public int? RequestedBy { get; set; }

        public DateTime? RequestedDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public int? InitiallyChangedBy { get; set; }

        public int? ChangedBy { get; set; }

        public DateTime? ChangeDate { get; set; }

        public int? EntityId { get; set; }

        [StringLength(250)]
        public string? EntityType { get; set; }

    }
}

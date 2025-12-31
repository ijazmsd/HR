using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("FeaturesPermissions")]
    public class FeaturesPermissions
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

    }
}

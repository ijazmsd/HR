using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Features")]
    public class Features
    {
        [Key]
        public int Id { get; set; }

        [StringLength(250)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Module { get; set; }

        public bool? IsCommon { get; set; }

        public int? SortOrder { get; set; }

        public int? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }
        [NotMapped]
        public List<Role>? Roles { get; set; }

    }
}

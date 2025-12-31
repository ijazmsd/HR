using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities
{
    [Table("Role")]
    public partial class Role
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(50)]
        public string? Name { get; set; }

        public int? RoleStatus { get; set; }

        public int? SeverityLevel { get; set; }
        [NotMapped]
        public bool IsChecked { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Language")]
    public class Languages
    {
        [Key]
        public int Id { get; set; }

        [Column("Language")]
        [StringLength(250)]
        public string? Language1 { get; set; }

        public int? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities
{
    public class Industry
    {
        [Key]
        public int Id { get; set; }

        [StringLength(250)]
        public string? Name { get; set; }

        public int? Status { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public bool? IsDeleted { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }
    }
}

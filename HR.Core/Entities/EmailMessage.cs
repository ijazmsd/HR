using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("EmailMessage")]
    public class EmailMessage
    {
        [Key]
        public int Id { get; set; }

        public int? EmailType { get; set; }

        [StringLength(255)]
        public string Subject { get; set; } = null!;

        public string HtmlBody { get; set; } = null!;
    }
}

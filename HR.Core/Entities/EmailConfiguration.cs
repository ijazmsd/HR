using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("EmailConfiguration")]
    public class EmailConfiguration
    {
        [Key]
        public int Id { get; set; }

        [StringLength(255)]
        public string MailAddress { get; set; } = null!;

        [StringLength(255)]
        public string MailPass { get; set; } = null!;

        [StringLength(255)]
        public string MailSmtp { get; set; } = null!;

        public int Port { get; set; }

        public bool? EnableSsl { get; set; }

        public bool? IsBodyHtml { get; set; }
    }
}

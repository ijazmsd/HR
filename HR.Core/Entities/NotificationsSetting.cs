using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("NotificationsSetting")]
    public class NotificationsSetting
    {
        [Key]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Name { get; set; }

        [StringLength(500)]
        public string? ShortDesc { get; set; }

        [StringLength(500)]
        public string? Module { get; set; }

        public bool? Enabled { get; set; }

        public int? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public DateTime? DeleteDate { get; set; }

    }
}

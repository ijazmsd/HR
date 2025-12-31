using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities
{
    [Table("UserPurchasedModules")]
    public class UserPurchasedModule
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Modules { get; set; }

        [Column("PaymentID")]
        [StringLength(500)]
        public string? PaymentId { get; set; }

        [StringLength(100)]
        public string? FormattedAmount { get; set; }

        [StringLength(100)]
        public string? FormattedFee { get; set; }

        [Column("IPAddress")]
        [StringLength(20)]
        public string? Ipaddress { get; set; }

        [StringLength(100)]
        public string? Status { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreateAt { get; set; }

        public int? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedDate { get; set; }

        public bool? IsDeleted { get; set; }

        public int? DeletedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }

        [Column("UserID")]
        public long? UserId { get; set; }

        public int PriceType { get; set; }

        [StringLength(20)]
        public string? CardNumber { get; set; }

        [StringLength(100)]
        public string? Company { get; set; }

        public int? NumberOfAllowedUsers { get; set; }

        public bool IsExpired { get; set; }

        [StringLength(500)]
        public string UnsubscribedModule { get; set; } = null!;
    }
}

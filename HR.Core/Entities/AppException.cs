using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("AppException")]
    public class AppException : BaseEntity
    {
        public string? UserId { get; set; } //null if exception occur before authentication

        public string? Url { get; set; }

        public string? Type { get; set; }

        public string? Message { get; set; }

        public string? InnerException { get; set; }

        public string? StackTrace { get; set; }

        public int UserType { get; set; }

        public string? RequestType { get; set; }

        public string? RequestBody { get; set; }

        [NotMapped]
        public new DateTime? ModifiedDate { get; set; }

        [NotMapped]
        public new int CreatedBy { get; set; }

        [NotMapped]
        public new int? ModifiedBy { get; set; }

        [NotMapped]
        public new int IsDeleted { get; set; } = 0;

        [NotMapped]
        public new DateTime? DeletedDate { get; set; }

        [NotMapped]
        public new int? DeletedBy { get; set; }

    }
}

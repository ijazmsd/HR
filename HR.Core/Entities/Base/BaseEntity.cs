using HR.Shared.Extentions;
using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities.Base
{
    public abstract class BaseEntity
    {
        [Key]
        public long ID { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now.ToTimeZoneTime("Arab Standard Time");

        public DateTime? ModifiedDate { get; set; }

        public int CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedDate { get; set; }

        public int? DeletedBy { get; set; }

    }
}

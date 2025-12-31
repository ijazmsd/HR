using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("TicketFollower", Schema = "hr")]
    public class TicketFollower : BaseEntity
    {
        public long TicketID { get; set; }

        public int FollowerID { get; set; }

    }
}

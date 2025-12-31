using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Announcement", Schema = "hr")]
    public class Announcement : BaseEntity
    {
        public required string Title { get; set; }

        public required string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long TeamID { get; set; } = 0;

    }
}

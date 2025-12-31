using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    public partial class Country
    {
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(100)]
        public string? Title { get; set; }

    }
}


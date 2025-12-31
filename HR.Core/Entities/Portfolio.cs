using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Portfolio")]
    public class Portfolio
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(500)]
        public string? PortfolioName { get; set; }

        public int? PortfolioStatus { get; set; }

        public int? CreatedBy { get; set; }

    }
}

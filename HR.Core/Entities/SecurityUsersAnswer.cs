using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    public class SecurityUsersAnswer
    {
        [Key]
        public int Id { get; set; }

        public int? QuestionId { get; set; }

        public int? UserId { get; set; }

        public string? Question { get; set; } /// Consider Question as Answer 

        public int? Status { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }
    }
}

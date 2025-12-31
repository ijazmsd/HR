using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities
{
    public class SecurityQuestions
    {
        [Key]
        public int Id { get; set; }
        public string Question { get; set; }
        public int? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
       
    }
}

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HR.Core.Entities
{
    [Table("User")]
    public partial class User
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Username { get; set; }

        [Column("UserID")]
        [StringLength(100)]
        public string? UserId { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? Position { get; set; }

        public int? UserStatus { get; set; }

        public int? RoleId { get; set; }

        public int? LanguageId { get; set; }

        public string? Password { get; set; }

        public string? ImageUrl { get; set; }

        public int? DepartmentId { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [StringLength(500)]
        public string? OrganizationName { get; set; }

        public int? CreatedBy { get; set; }

        [StringLength(100)]
        public string? CreatedInModule { get; set; }

        public string? ProfileCoverImageUrl { get; set; }

        public bool IsNew { get; set; }

        public string? RefreshToken { get; set; }
        public string? AccessToken { get; set; }

    }
}

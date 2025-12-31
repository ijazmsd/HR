using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("CRMGeneralSettings")]
    public partial class CrmgeneralSettings
    {
        [Key]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Name { get; set; }

        [StringLength(500)]
        public string? TimeZoneId { get; set; }

        [StringLength(500)]
        public string? TimeFormat { get; set; }

        public int? LanguageId { get; set; }

        public int? CareerSiteManagerId { get; set; }

        public int? IndustryId { get; set; }

        public int? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? CreatedBy { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

    }
}

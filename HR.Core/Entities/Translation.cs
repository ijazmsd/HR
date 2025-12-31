using HR.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Core.Entities
{
    [Table("Translation", Schema = "hr")]
    public class Translation : BaseEntity
    {
        public string? Url { get; set; }
        public string TranslationKey { get; set; }
        public int? TranslationType { get; set; }
        public string Value_Ar { get; set; }
        public string? Value_En { get; set; }
        public string? ReferenceScreen { get; set; }

    }
}

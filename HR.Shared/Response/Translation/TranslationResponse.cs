namespace HR.Shared.Response.Translation
{
    public class TranslationResponse
    {
        public long TranslationId { get; set; }
        public string? Url { get; set; }
        public string TranslationKey { get; set; }
        public int? TranslationType { get; set; }
        public string Value_Ar { get; set; }
        public string? Value_En { get; set; }
        public string? ReferenceScreen { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}

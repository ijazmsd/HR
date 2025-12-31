namespace HR.Shared.Request.Translation
{
    public class TranslationRequest
    {
        public long TranslationId { get; set; }
        public string? Url { get; set; }
        public string TranslationKey { get; set; }
        public int? TranslationType { get; set; }
        public string Value_Ar { get; set; }
        public string? Value_En { get; set; }
        public string? ReferenceScreen { get; set; }
    }
}

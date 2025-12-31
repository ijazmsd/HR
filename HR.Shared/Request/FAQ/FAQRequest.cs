namespace HR.Shared.Request.FAQ
{
    public class FAQRequest
    {
        public int Id { get; set; }

        public string? Question { get; set; }

        public string? Answer { get; set; }

        public int? ModuleId { get; set; }

        public string? LanguageName { get; set; }
    }
}

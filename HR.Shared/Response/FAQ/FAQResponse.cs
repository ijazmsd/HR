using System.ComponentModel.DataAnnotations;

namespace HR.Shared.Response.FAQ
{
    public class FAQResponse
    {
        public int Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
        public string? LanguageName { get; set; }
    }
}

namespace HR.Shared.Response.GeneralSetting
{
    public class GeneralSettingResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? TimeZoneId { get; set; }
        public string? TimeFormat { get; set; }
        public int? LanguageId { get; set; }
        public int? CareerSiteManagerId { get; set; }
        public int? IndustryId { get; set; }
        public int? Status { get; set; }
    }
}

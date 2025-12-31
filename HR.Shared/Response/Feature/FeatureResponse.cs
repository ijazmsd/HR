namespace HR.Shared.Response.Feature
{
    public class FeatureResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Module { get; set; }
        public bool? IsCommon { get; set; }
        public int? SortOrder { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}

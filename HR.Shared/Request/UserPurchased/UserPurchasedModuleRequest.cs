namespace HR.Shared.Request.UserPurchased
{
    public class UserPurchasedModuleRequest
    {
        public int Id { get; set; }
        public bool IsExpired { get; set; }
        public string? FormattedAmount { get; set; }
        public string? FormattedFee { get; set; }
        public string? CardNumber { get; set; }
        public string? Company { get; set; }
    }
}

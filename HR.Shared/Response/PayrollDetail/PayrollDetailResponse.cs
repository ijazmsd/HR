
namespace HR.Shared.Response.PayrollDetail
{
    public class PayrollDetailResponse
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? RollName { get; set; }
        public string? PayrollName { get; set; }
        public DateTime PaymentDate { get; set; }
        public long PayrollID { get; set; }
        public string EmployeeID { get; set; }
        public decimal Salary { get; set; } = 0;
    }
}

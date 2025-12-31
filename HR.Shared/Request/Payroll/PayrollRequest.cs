using HR.Shared.Request.PayrollDetail;

namespace HR.Shared.Request.Payroll
{
    public class PayrollRequest
    {
        public long ID { get; set; }
        public required string PayrollName { get; set; }
        public DateTime PaymentDate { get; set; }
        public required List<PayrollDetailRequest> PayrollDetailRequests { get; set; }
    }
}

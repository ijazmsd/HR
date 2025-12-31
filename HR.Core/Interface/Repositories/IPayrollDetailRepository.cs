using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.PayrollDetail;

namespace HR.Core.Interface.Repositories
{
    public interface IPayrollDetailRepository : IAsyncRepository<PayrollDetail>
    {
        Task<PayrollDetailResponse> GetByID(long payrollId);
    }
}

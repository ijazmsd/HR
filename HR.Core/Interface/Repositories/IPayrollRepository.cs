using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Payroll;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IPayrollRepository : IAsyncRepository<Payroll>
    {
        Task<PaginationResponse> GetAll(int UserId, PayrollFilterRequest? payrollFilterRequest);
    }
}

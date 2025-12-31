using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.ApprovalCycle;

namespace HR.Core.Interface.Repositories
{
    public interface IApprovalCycleManagerRepository : IAsyncRepository<ApprovalCycleManagers>
    {
        Task<List<ApprovalCycleResponse>> GetApprovalCycle(string Module);
    }
}

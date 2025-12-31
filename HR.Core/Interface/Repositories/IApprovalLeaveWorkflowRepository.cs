using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IApprovalLeaveWorkflowRepository : IAsyncRepository<ApprovalLeaveWorkflow>
    {
        Task<ApprovalLeaveWorkflow> GetById(int Id);
    }
}

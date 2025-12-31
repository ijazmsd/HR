using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class ApprovalLeaveWorkflowRepository : EFRepository<ApprovalLeaveWorkflow>, IApprovalLeaveWorkflowRepository
    {
        private readonly HRDbContext _dbContext;

        public ApprovalLeaveWorkflowRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task AddWorkflowAsync(ApprovalLeaveWorkflow workflow)
        {
            throw new NotImplementedException();
        }

        public async Task<ApprovalLeaveWorkflow> GetById(int Id)
        {
            return await _dbContext.approvalLeaveWorkflows.Where(x => x.ID == Id).FirstOrDefaultAsync();
        }

        public Task UpdateWorkflowAsync(ApprovalLeaveWorkflow workflow)
        {
            throw new NotImplementedException();
        }
    }
}

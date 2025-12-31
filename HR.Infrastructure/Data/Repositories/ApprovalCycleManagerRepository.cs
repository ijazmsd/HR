using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Response.ApprovalCycle;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class ApprovalCycleManagerRepository : EFRepository<ApprovalCycleManagers>, IApprovalCycleManagerRepository
    {

        private readonly HRDbContext _dbContext;

        public ApprovalCycleManagerRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ApprovalCycleResponse>> GetApprovalCycle(string Module)
        {

            return await (from acm in _dbContext.ApprovalCycleManagers
                          join r in _dbContext.Roles on acm.RoleId equals r.Id
                          join f in _dbContext.Features on acm.FeatureId equals f.Id
                          join d in _dbContext.Departments on acm.DepartmentId equals d.Id
                          where acm.Module.Trim() == Module.Trim()
                          select new ApprovalCycleResponse
                          {
                              Id = acm.Id,
                              Status = acm.Status,
                              CreatedDate = acm.CreatedDate,
                              FeatureId = f.Id,
                              DepartmentId = d.Id,
                              DepartmentName = d.Name,
                              Feature = f.Name,
                              Role = r.Name,
                              TotalMembers = _dbContext.Users.Count(x => x.DepartmentId == d.Id)
                          }).Where(u => u.Status == (int)ApprovalCycleStatus.Active).ToListAsync();

        }
    }
}

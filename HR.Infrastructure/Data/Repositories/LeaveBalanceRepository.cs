using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class LeaveBalanceRepository : EFRepository<LeaveBalance>, ILeaveBalanceRepository
    {
        private readonly HRDbContext _dbContext;
        public LeaveBalanceRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LeaveBalance?> GetByEmployeeIdAndLeaveTypeIdAndYear(int employeeId, int leaveTypeId, int year)
        {
            return await _dbContext.leaveBalances
                .FirstOrDefaultAsync(lb => lb.EmployeeId == employeeId && lb.LeaveTypeId == leaveTypeId && lb.Year == year);
        }
    }
}

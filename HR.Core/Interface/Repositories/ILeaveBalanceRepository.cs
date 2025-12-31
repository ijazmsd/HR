using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface ILeaveBalanceRepository:IAsyncRepository<LeaveBalance>
    {
        Task<LeaveBalance?> GetByEmployeeIdAndLeaveTypeIdAndYear(int employeeId, int leaveTypeId, int year);
    }
}

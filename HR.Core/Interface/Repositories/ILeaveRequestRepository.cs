using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Leave;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface ILeaveRequestRepository:IAsyncRepository<LeaveRequest>
    {
        Task<LeaveRequest> GetById(long Id);
        Task<int> GetTotalLeaveTaken(int Id);
        Task<int> GetLeaveBalance(int userId, long leaveTypeId);
        Task<PaginationResponse> GetAll(int UserId, LeaveFilterRequest? leaveFilterRequest);
        Task<PaginationResponse> GetAllLeaveForAdminAndOwner(int UserId, LeaveFilterRequest? leaveFilterRequest);
    }
}

using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Request.Leave;
using HR.Shared.Response.Leave;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class LeaveRequestRepository : EFRepository<LeaveRequest>, ILeaveRequestRepository
    {
        private readonly HRDbContext _dbContext;

        public LeaveRequestRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginationResponse> GetAll(int UserId, LeaveFilterRequest? leaveFilterRequest)
        {
            var query = from leave in _dbContext.LeaveRequests
                        join employee in _dbContext.Users on leave.EmployeeId equals employee.Id
                        join leaveType in _dbContext.LeaveTypes on leave.LeaveTypeId equals leaveType.ID
                        where (leave.CreatedBy == UserId)
                            // && (!leaveFilterRequest.RequestFrom.HasValue || leave.StartDate >= leaveFilterRequest.RequestFrom)
                            //&& (!leaveFilterRequest.RequestTo.HasValue || leave.EndDate <= leaveFilterRequest.RequestTo)
                        orderby leave descending
                        select new LeaveResponse
                        {
                            Id = leave.ID,
                            EmployeeName = employee.FirstName + " " + employee.LastName,
                            LeaveType = leaveType.LeaveName,
                            RequestDate = leave.RequestDate,
                            StartDate = leave.StartDate,
                            EndDate = leave.EndDate,
                            TotalDays = leave.TotalDays,
                            Reason = leave.Reason,
                            Status = leave.Status,
                            // ApprovedByName = approver != null ? approver.FirstName + " " + approver.LastName : null,
                            ApprovalDate = leave.ApprovalDate,
                            Comments = leave.Comments
                        };

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(leaveFilterRequest?.PageSize ?? 10));

            var paginatedData = await query
                .Skip((leaveFilterRequest?.PageNumber - 1 ?? 0) * (leaveFilterRequest?.PageSize ?? 10))
                .Take(leaveFilterRequest?.PageSize ?? 10)
                .ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = leaveFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = leaveFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }
        public async Task<PaginationResponse> GetAllLeaveForAdminAndOwner(int UserId, LeaveFilterRequest? leaveFilterRequest)
        {
            var query = from leave in _dbContext.LeaveRequests
                        join employee in _dbContext.Users on leave.EmployeeId equals employee.Id
                        join leaveType in _dbContext.LeaveTypes on leave.LeaveTypeId equals leaveType.ID
                        where (leave.CreatedBy == UserId || leave.CreatedBy!=UserId)
                        // && (!leaveFilterRequest.RequestFrom.HasValue || leave.StartDate >= leaveFilterRequest.RequestFrom)
                        //&& (!leaveFilterRequest.RequestTo.HasValue || leave.EndDate <= leaveFilterRequest.RequestTo)
                        orderby leave descending
                        select new LeaveResponse
                        {
                            Id = leave.ID,
                            EmployeeName = employee.FirstName + " " + employee.LastName,
                            LeaveType = leaveType.LeaveName,
                            RequestDate = leave.RequestDate,
                            StartDate = leave.StartDate,
                            EndDate = leave.EndDate,
                            TotalDays = leave.TotalDays,
                            Reason = leave.Reason,
                            Status = leave.Status,
                            // ApprovedByName = approver != null ? approver.FirstName + " " + approver.LastName : null,
                            ApprovalDate = leave.ApprovalDate,
                            Comments = leave.Comments
                        };

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(leaveFilterRequest?.PageSize ?? 10));

            var paginatedData = await query
                .Skip((leaveFilterRequest?.PageNumber - 1 ?? 0) * (leaveFilterRequest?.PageSize ?? 10))
                .Take(leaveFilterRequest?.PageSize ?? 10)
                .ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = leaveFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = leaveFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }
        public async Task<LeaveRequest> GetById(long Id)
        {
            return await _dbContext.LeaveRequests.Where(x => x.ID == Id).FirstOrDefaultAsync();
        }
        public async Task<int> GetTotalLeaveTaken(int userId)
        {
            return await _dbContext.LeaveRequests
                .Where(x => x.CreatedBy == userId && x.Status == (int)LeaveRequestStatus.Approved)
                .SumAsync(x => Convert.ToInt32(x.ID));
        }

        public async Task<int> GetLeaveBalance(int userId, long leaveTypeId)
        {
            int currentYear = DateTime.Now.Year;
            var leaveBalance = await _dbContext.leaveBalances
                .FirstOrDefaultAsync(x => x.EmployeeId == userId && x.LeaveTypeId == leaveTypeId && x.Year == currentYear);
            if (leaveBalance == null)
            {
                return 0;
            }

            int totalLeaveTaken = await _dbContext.LeaveRequests
                .Where(x => x.EmployeeId == userId && x.LeaveTypeId == leaveTypeId && x.Status == (int)LeaveRequestStatus.Approved
                            && x.StartDate.Year == currentYear)
                .SumAsync(x => x.TotalDays);

            int remainingLeave = leaveBalance.TotalDays - totalLeaveTaken;
            return remainingLeave;
        }

    }
}

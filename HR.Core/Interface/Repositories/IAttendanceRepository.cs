using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Attendance;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IAttendanceRepository : IAsyncRepository<Attendance>
    {
        Task ClockInAsync(int employeeId, DateTime clockInTime);
        Task<PaginationResponse> GetAll(int UserId, AttendanceFilterRequest? attendanceFilterRequest);
        Task<Attendance> GetByEmployeeIdAndDate(int employeeID, DateTime date);
    }
}

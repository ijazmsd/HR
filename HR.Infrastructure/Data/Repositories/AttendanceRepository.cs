using DocumentFormat.OpenXml.InkML;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.Attendance;
using HR.Shared.Response.Attendance;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class AttendanceRepository : EFRepository<Attendance>, IAttendanceRepository
    {

        private readonly HRDbContext _dbContext;

        public AttendanceRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task ClockInAsync(int employeeId, DateTime clockInTime)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginationResponse> GetAll(int userId, AttendanceFilterRequest? attendanceFilterRequest)
        {

            var query = from emp in _dbContext.Employees
                        join att in _dbContext.Attendances on Convert.ToInt32(emp.EmployeeId) equals att.EmployeeID
                        where (emp.ModuleId == attendanceFilterRequest.ModuleId && att.CreatedBy == userId)
                              && (string.IsNullOrEmpty(attendanceFilterRequest.Search)
                                  || emp.FirstName.Contains(attendanceFilterRequest.Search)
                                  || emp.LastName.Contains(attendanceFilterRequest.Search)
                                  || emp.Position.Contains(attendanceFilterRequest.Search))
                               && (!attendanceFilterRequest.StartDate.HasValue || att.Date >= attendanceFilterRequest.StartDate)
                               && (!attendanceFilterRequest.EndDate.HasValue || att.Date <= attendanceFilterRequest.EndDate)
                        orderby att.ID descending
                        select new AttendanceResponse
                        {
                            ID = att.ID,
                            FullName = emp.FirstName + " " + emp.LastName,
                            AttendanceDate = att.Date,
                            AttendanceStatus = att.AttendanceStatus,
                            ClockIn = att.ClockIn,
                            ClockOut = att.ClockOut,
                        };

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(attendanceFilterRequest?.PageSize ?? 10));
            var paginatedData = await query.Skip((attendanceFilterRequest?.PageNumber - 1 ?? 0) * (attendanceFilterRequest?.PageSize ?? 10)).Take(attendanceFilterRequest?.PageSize ?? 10).ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = attendanceFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = attendanceFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<Attendance> GetByEmployeeIdAndDate(int employeeId, DateTime date)
        {
            return await _dbContext.Set<Attendance>()
                .FirstOrDefaultAsync(a => a.EmployeeID == employeeId && a.Date.Date == date.Date);
        }
    }
}

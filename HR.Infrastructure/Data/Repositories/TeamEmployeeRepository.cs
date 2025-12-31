using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Employee;
using HR.Shared.Response.Shared;
using HR.Shared.Response.Team;
using HR.Shared.Response.TeamEmployee;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TeamEmployeeRepository : EFRepository<TeamEmployee>, ITeamEmployeeRepository
    {

        private readonly HRDbContext _dbContext;

        public TeamEmployeeRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TeamEmployee> GetExistingTeamEmployee(long teamId, int employeeId)
        {
            return await _dbContext.TeamEmployees.Where(et => et.TeamID == teamId && et.EmployeeID == employeeId).FirstOrDefaultAsync();
        }

        public async Task<PaginationResponse> GetAll(int UserId, EmployeeFilterRequest? employeeFilterRequest)
        {
            var query = (from emp in _dbContext.Employees
                         join et in _dbContext.TeamEmployees on Convert.ToInt32(emp.EmployeeId) equals et.EmployeeID
                         join t in _dbContext.Teams on et.TeamID equals t.ID
                         join s in _dbContext.Shifts on t.ShiftID equals s.ID
                         where emp.ModuleId == employeeFilterRequest.ModuleId && (et.CreatedBy == UserId || et.EmployeeID == UserId)
                               && (string.IsNullOrEmpty(employeeFilterRequest.Search)
                                   || t.Name.Contains(employeeFilterRequest.Search))
                         orderby et.CreatedDate descending
                         select new { TeamId = t.ID, TeamName = t.Name, ShiftId = s.ID, ShiftName = s.Name, ShiftStartTime = s.StartTime, ShiftEndTime = s.EndTime, TeamLeadID = t.TeamLeadID })
                        .Distinct()
                        .Select(x => new TeamEmployeeResponse
                        {
                            TeamLeadID = (int)x.TeamLeadID,
                            TeamId = (int)x.TeamId,
                            TeamName = x.TeamName,
                            ShiftName = x.ShiftName,
                            ShiftId = (int)x.ShiftId,
                            ShifStartTime = x.ShiftStartTime,
                            ShifEndTime = x.ShiftEndTime,
                            TeamLeadName = _dbContext.Employees
                            .Where(e => Convert.ToInt32(e.EmployeeId) == (int)x.TeamLeadID)
                            .Select(e => e.FirstName + " " + e.LastName)
                            .FirstOrDefault()
                        });

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(employeeFilterRequest?.PageSize ?? 10));
            var paginatedData = await query.Skip((employeeFilterRequest?.PageNumber - 1 ?? 0) * (employeeFilterRequest?.PageSize ?? 10)).Take(employeeFilterRequest?.PageSize ?? 10).ToListAsync();
            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = employeeFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = employeeFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<TeamEmployeeDetailResponse> GetById(long teamId)
        {
            var query = from emp in _dbContext.Employees
                        join d in _dbContext.Departments on emp.DepartmentId equals d.Id into deptJoin
                        from dept in deptJoin.DefaultIfEmpty()
                        join et in _dbContext.TeamEmployees on Convert.ToInt32(emp.EmployeeId) equals et.EmployeeID into employeeteamjoin
                        from employeeteam in employeeteamjoin.DefaultIfEmpty()
                        join t in _dbContext.Teams on employeeteam.TeamID equals t.ID into teamJoin
                        from team in teamJoin.DefaultIfEmpty()
                        join s in _dbContext.Shifts on team.ShiftID equals s.ID into shiftJoin
                        from shift in shiftJoin.DefaultIfEmpty()
                        where team.ID == teamId 
                        group new { emp, dept, team, shift } by new { team.ID, team.Name, team.TeamLeadID } into g
                        select new TeamEmployeeDetailResponse
                        {
                            TeamLeadID = g.Key.TeamLeadID,
                            TeamID = g.Key.ID,
                            TeamName = g.Key.Name,
                            ShiftName = g.Select(x => x.shift.Name).FirstOrDefault(),
                            ShiftID = g.Select(x => x.shift.ID).FirstOrDefault(),
                            TeamEmployeeList = g.Select(x => new TeamEmployeeListResponse
                            {
                                EmployeeId = Convert.ToInt32(x.emp.EmployeeId),
                                EmployeeName = x.emp.FirstName + " " + x.emp.LastName,
                                DepartmentName = x.dept.Name,
                                Position = x.emp.Position,
                            }).ToList()
                        };

            return await query.FirstOrDefaultAsync();
        }
        public async Task<PaginationResponse> GetUnclassifiedEmployees(int UserId, EmployeeFilterRequest employeeFilterRequest)
        {
            
            var query = _dbContext.Employees
                .Where(e =>
                    !_dbContext.TeamEmployees.Any(te => te.EmployeeID == Convert.ToInt32( e.EmployeeId)) && 
                    !_dbContext.Teams.Any(t => t.TeamLeadID == Convert.ToInt32(e.EmployeeId)) &&            
                    e.CreatedBy == UserId)                                         
                .Select(e => new UnclassifiedEmployeesResponse
                {
                    Id = Convert.ToInt32(e.EmployeeId),
                    FullName = e.FirstName + " " + e.LastName,
                    FirstName = e.FirstName,
                    LastName = e.LastName
                });

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(employeeFilterRequest?.PageSize ?? 10));

            var paginatedData = await query
                .Skip((employeeFilterRequest?.PageNumber - 1 ?? 0) * (employeeFilterRequest?.PageSize ?? 10))
                .Take(employeeFilterRequest?.PageSize ?? 10)
                .ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = employeeFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = employeeFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }
        public async Task<List<UnclassifiedEmployeesResponse>> GetTeamLeads(int UserId)
        {
            var query = await _dbContext.Employees
                .Where(e => !_dbContext.TeamEmployees.Any(te => te.EmployeeID == Convert.ToInt32( e.EmployeeId)) &&
                            !_dbContext.Teams.Any(te => te.TeamLeadID == Convert.ToInt32(e.EmployeeId)) &&
                            e.CreatedBy == UserId)
                .Select(e => new UnclassifiedEmployeesResponse
                {
                    Id = Convert.ToInt32(e.EmployeeId),
                    FullName = e.FirstName + " " + e.LastName,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                }).ToListAsync();
            return query;
        }
    }
}

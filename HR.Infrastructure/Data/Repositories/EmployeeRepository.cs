using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Extentions;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Employee;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class EmployeeRepository : EFRepository<Employee>, IEmployeeRepository
    {

        private readonly HRDbContext _dbContext;

        public EmployeeRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<EmployeeResponse> GetById(int EmployeeId)
        {
            var query = from emp in _dbContext.Employees
                        join d in _dbContext.Departments on emp.DepartmentId equals d.Id into deptJoin
                        from dept in deptJoin.DefaultIfEmpty()
                        join empt in _dbContext.EmploymentTypes on emp.EmploymentTypeId equals empt.Id into emptJoin
                        from empt in emptJoin.DefaultIfEmpty()
                        join g in _dbContext.Genders on emp.GenderId equals g.Id into genderJoin
                        from gender in genderJoin.DefaultIfEmpty()
                        join n in _dbContext.Nationalities on emp.NationalityId equals n.Id into nationalityJoin
                        from nationality in nationalityJoin.DefaultIfEmpty()
                        where emp.Id == EmployeeId
                        select new EmployeeResponse
                        {
                            Id = emp.Id,
                            FirstName = emp.FirstName,
                            LastName = emp.LastName,
                            FullName = emp.FirstName + " " + emp.LastName,
                            Email = emp.Email,
                            Address = emp.Address,
                            DateofBirth = emp.DateofBirth,
                            JoinedDate = emp.JoinedDate,
                            EmployeeId = emp.EmployeeId,
                            Position = emp.Position,
                            Region = emp.Region,
                            IsActive = emp.IsActive,
                            EmployeeType = empt.EmployeeType,
                            GenderName = gender.GenderName,
                            NationalityName = nationality.NationalityName,
                            JobTitle = emp.JobTitle,
                            MartialStatus = emp.MartialStatus,
                            DepartmentId = emp.DepartmentId,
                            EmergencyContact = emp.EmergencyContact,
                            WorkEmail = emp.WorkEmail,
                            Eductaion = emp.Eductaion,
                            Phone = emp.Phone,
                            NationalityId = emp.NationalityId,
                            NationalId = emp.NationalId,
                            EmploymentTypeId = emp.EmploymentTypeId,
                            EmployeePhoto = emp.EmployeePhoto,
                            ManagerId = emp.ManagerId,
                            GenderId = emp.GenderId,
                            ModuleId = emp.ModuleId,
                            RoleId = (int)emp.RoleId,
                            EndofProbation = emp.EndofProbation
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<PaginationResponse> GetAll(int UserId, EmployeeFilterRequest? employeeFilterRequest)
        {
            var query = from emp in _dbContext.Employees
                        join d in _dbContext.Departments on emp.DepartmentId equals d.Id into deptJoin
                        from dept in deptJoin.DefaultIfEmpty()
                        join empt in _dbContext.EmploymentTypes on emp.EmploymentTypeId equals empt.Id into emptJoin
                        from empt in emptJoin.DefaultIfEmpty()
                        join g in _dbContext.Genders on emp.GenderId equals g.Id into genderJoin
                        from gender in genderJoin.DefaultIfEmpty()
                        join n in _dbContext.Nationalities on emp.NationalityId equals n.Id into nationalityJoin
                        from nationality in nationalityJoin.DefaultIfEmpty()
                        where emp.ModuleId == employeeFilterRequest.ModuleId
                        && (!employeeFilterRequest.IsActive.HasValue || emp.IsActive == employeeFilterRequest.IsActive.Value)
                        && emp.CreatedBy == UserId
                        && (string.IsNullOrEmpty(employeeFilterRequest.Search) ||
                        emp.FirstName.Contains(employeeFilterRequest.Search) ||
                        emp.LastName.Contains(employeeFilterRequest.Search) ||
                        dept.Name.Contains(employeeFilterRequest.Search) ||
                        emp.Position.Contains(employeeFilterRequest.Search))
                        orderby emp.CreatedDate descending
                        select new EmployeeResponse
                        {
                            EmployeeId = emp.EmployeeId,
                            FirstName = emp.FirstName,
                            LastName = emp.LastName,
                            FullName = emp.FirstName + " " + emp.LastName,
                            Email = emp.Email,
                            Address = emp.Address,
                            DateofBirth = emp.DateofBirth,
                            JoinedDate = emp.JoinedDate,
                            Position = emp.Position,
                            Region = emp.Region,
                            IsActive = emp.IsActive,
                            EmployeeType = empt.EmployeeType,
                            GenderName = gender.GenderName,
                            NationalityName = nationality.NationalityName,
                            EmployeePhoto = emp.EmployeePhoto,
                            Id =emp.Id,
                            DepartmentName = dept.Name
                        };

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

        public async Task<List<EmployeeDropdwonListResponse>> GetAllForDropdownlist()
        {
            return await _dbContext.Employees
                .Select(x => new EmployeeDropdwonListResponse
                {
                    Id = Convert.ToInt32(x.EmployeeId),
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                }).ToListAsync();
        }

        public async Task<Employee> GetEmployeeById(int EmployeeId)
        {
            return await _dbContext.Employees.Where(x => x.EmployeeId == EmployeeId.ToString()).FirstOrDefaultAsync();
        }
    }

}

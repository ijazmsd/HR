
using DocumentFormat.OpenXml.Office2013.Word;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Response.Department;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class DepartmentRepository : EFRepository<Department>, IDepartmentRepository
    {

        private readonly HRDbContext _dbContext;

        public DepartmentRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DepartmentResponse>> GetAll(int UserId)
        {
            return await _dbContext.Departments.Where(x => x.IsDeleted != true)
               .Select(d => new DepartmentResponse
               {
                   Id = d.Id,
                   Name = d.Name
               }).ToListAsync();
        }
        public async Task<List<DepartmentMangerResponse>> GetDepartmentManager(int UserId)
        {
            var departments = await (
                   from d in _dbContext.Departments.Where(x => x.Status == (int)DepartmentStatus.Active
                                                     && x.CreatedBy == UserId)
                   join u in _dbContext.Users.Where(x => x.UserStatus == (int)UserStatus.Active && x.CreatedBy == UserId)
                   on d.DepartmentManagerId equals u.Id into TempUser
                   from m in TempUser.DefaultIfEmpty()
                   select new DepartmentMangerResponse
                   {
                       MangerId = m.Id,
                       ManagerName = m.FirstName + " " + m.LastName,
                   }).ToListAsync();

            return departments.Where(p => p.MangerId != null && p.ManagerName != null).ToList();
        }

        public async Task<Department> GetById(int Id)
        {
            return await _dbContext.Departments.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
    }
}

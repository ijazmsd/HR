using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.EmployeeRole;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class EmployeeRoleRepository : EFRepository<EmployeeRole>, IEmployeeRoleRepository
    {
        private readonly HRDbContext _dbContext;

        public EmployeeRoleRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<EmployeeRoleResponse>> GetAll(int UserId)
        {
            return await _dbContext.EmployeeRoles.Where(x => x.CreatedBy == UserId && x.IsDeleted != true)
               .Select(e => new EmployeeRoleResponse
               {
                   Id = e.ID,
                   Name = e.Name,
                   CreatedDate = e.CreatedDate,
                   Status = e.IsActive ? "Active" : "InActive",
               }).ToListAsync();
        }
    }
}

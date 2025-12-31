using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.EmploymentType;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class EmploymentTypeRepository : EFRepository<EmploymentType>, IEmploymentTypeRepository
    {

        private readonly HRDbContext _dbContext;

        public EmploymentTypeRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<EmploymentTypeResponse>> GetAll(int UserId)
        {
            return await _dbContext.EmploymentTypes.Where(x => x.IsDeleted != true)
                .Select(et => new EmploymentTypeResponse
                {
                    ID = et.Id,
                    EmployeeType = et.EmployeeType ?? "",
                }).ToListAsync();
        }

    }
}

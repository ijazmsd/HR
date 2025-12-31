using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PerformanceReviewEmployeeRepository : EFRepository<PerformanceReviewEmployee>, IPerformanceReviewEmployeeRepository
    {

        private readonly HRDbContext _dbContext;

        public PerformanceReviewEmployeeRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PerformanceReviewEmployee> GetByPerformanceReviewEmployeeId(long EmployeeId)
        {
            return await _dbContext.PerformanceReviewEmployees.Where(x => x.EmployeeID == EmployeeId).FirstOrDefaultAsync();
        }

        public async Task<PerformanceReviewEmployee> GetByPerformanceReviewId(long performanceReviewId)
        {
            return await _dbContext.PerformanceReviewEmployees.Where(x=>x.PerformanceReviewID== performanceReviewId).FirstOrDefaultAsync();
        }
    }
}

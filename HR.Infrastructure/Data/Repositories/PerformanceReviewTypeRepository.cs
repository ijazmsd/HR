using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;

namespace HR.Infrastructure.Data.Repositories
{
    public class PerformanceReviewTypeRepository : EFRepository<PerformanceReviewType>, IPerformanceReviewTypeRepository
    {

        private readonly HRDbContext _dbContext;

        public PerformanceReviewTypeRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

    }
}

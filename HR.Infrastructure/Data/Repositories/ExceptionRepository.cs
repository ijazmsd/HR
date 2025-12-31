using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;

namespace HR.Infrastructure.Data.Repositories
{
    public class ExceptionRepository : IExceptionRepository
    {

        public readonly LoggingDbContext _dbContext;

        public ExceptionRepository(LoggingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AppException> AddAsync(AppException entity)
        {
            await _dbContext.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

    }
}

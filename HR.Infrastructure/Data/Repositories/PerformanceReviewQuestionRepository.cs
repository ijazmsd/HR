using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PerformanceReviewQuestionRepository : EFRepository<PerformanceReviewQuestion>, IPerformanceReviewQuestionRepository
    {

        private readonly HRDbContext _dbContext;

        public PerformanceReviewQuestionRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PerformanceReviewQuestion> GetQuestionByPerformanceReviewId(long performanceReviewId)
        {
            return await _dbContext.PerformanceReviewQuestions.Where(x => x.PerformanceReviewID == performanceReviewId).FirstOrDefaultAsync();
        }
        public async Task<List<PerformanceReviewQuestion>> GetQuestionListByPerformanceReviewId(long performanceReviewId)
        {
            return await _dbContext.PerformanceReviewQuestions.Where(x => x.PerformanceReviewID == performanceReviewId).ToListAsync();
        }
    }
}

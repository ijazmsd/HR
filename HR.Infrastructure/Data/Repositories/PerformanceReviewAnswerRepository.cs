using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PerformanceReviewAnswerRepository : EFRepository<PerformanceReviewAnswer>, IPerformanceReviewAnswerRepository
    {

        private readonly HRDbContext _dbContext;

        public PerformanceReviewAnswerRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PerformanceReviewAnswer> GetAnswerByQuestionAndEmployeeId(long QuestionId, long EmployeeId)
        {
            return await _dbContext.PerformanceReviewAnswers.Where(x => x.PerformanceReviewQuestionID == QuestionId && x.PerformanceReviewEmployeeID == EmployeeId).FirstOrDefaultAsync();
        }
    }
}

using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.SecurityUser;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class SecurityUserRepository : EFRepository<SecurityUsersAnswer>, ISecurityUserRepository
    {
        private readonly HRDbContext _dbContext;

        public SecurityUserRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<SecurityUsersAnswer> GetQuestionByUserId(int Id, int questionId)
        {
            return await _dbContext.SecurityUsersAnswers.Where(
                x => x.UserId == Id && x.QuestionId== questionId ).FirstOrDefaultAsync();
        }

        //public async Task<SecurityUserResponse> GetUserSecurity(int Id)
        //{
        //    var query = from q in _dbContext.SecurityUsersAnswers
        //                join u in _dbContext.Users on q.UserId equals u.Id into userGroup
        //                from user in userGroup.DefaultIfEmpty()
        //                join r in _dbContext.Roles on user.RoleId equals r.Id into roleGroup
        //                from role in roleGroup.DefaultIfEmpty()
        //                where user.Id == Id
        //                select new SecurityUserResponse
        //                {
        //                    Id = q.Id,
        //                    Question = q.Question,
                            
        //                };

        //    return await query.FirstOrDefaultAsync();
        //}
    }
}

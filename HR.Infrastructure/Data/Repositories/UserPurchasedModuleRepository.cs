using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.UserPurchased;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class UserPurchasedModuleRepository : EFRepository<UserPurchasedModule>, IUserPurchasedModuleRepository
    {

        private readonly HRDbContext _dbContext;

        public UserPurchasedModuleRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<UserPurchasedModuleResponse>> GetPurchasedModuleByUserID(long UserID, bool? IsExpired = null)
        {
            return await _dbContext.UserPurchasedModules
                .Where(u => u.UserId == UserID && (IsExpired == null || u.IsExpired == IsExpired))
                .Select(u => new UserPurchasedModuleResponse
                {
                    FormattedAmount = u.FormattedAmount,
                    FormattedFee = u.FormattedFee,
                    CardNumber = u.CardNumber,
                    Company = u.Company
                })
                .ToListAsync();
        }

        public async Task<UserPurchasedModule> GetPurchasedModuleById(int Id)
        {
            return await _dbContext.UserPurchasedModules.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }

    }
}

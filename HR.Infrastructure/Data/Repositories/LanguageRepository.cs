using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Language;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class LanguageRepository : EFRepository<Languages>, ILanguageRepository
    {

        private readonly HRDbContext _dbContext;

        public LanguageRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<LanguageResponse>> GetAll(int UserId)
        {
            return await _dbContext.Languages
                .Select(x => new LanguageResponse
                {
                    Id = x.Id,
                    Language1 = x.Language1
                }).ToListAsync();
        }
    }
}

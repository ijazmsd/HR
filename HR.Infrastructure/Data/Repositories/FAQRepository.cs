using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.FAQ;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class FAQRepository : EFRepository<FAQ>, IFAQRepository
    {

        private readonly HRDbContext _dbContext;

        public FAQRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<FAQResponse>> GetAll(int ModuleId)
        {
            return await _dbContext.FAQs.Where(x => x.ModuleId == ModuleId)
               .Select(t => new FAQResponse
               {
                   Id = t.Id,
                   LanguageName = t.LanguageName,
                   Question = t.Question,
                   Answer = t.Answer,
               }).ToListAsync();

        }

        public async Task<FAQ> GetById(int Id)
        {
           return await _dbContext.FAQs.Where(x=>x.Id==Id).FirstOrDefaultAsync();
        }

    }
}

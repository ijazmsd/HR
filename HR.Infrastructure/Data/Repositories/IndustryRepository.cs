using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Industry;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class IndustryRepository : EFRepository<Industry>, IIndustryRepository
    {

        private readonly HRDbContext _dbContext;

        public IndustryRepository(HRDbContext coreDbContext) : base(coreDbContext)
        {
            _dbContext = coreDbContext;
        }

        public async Task<List<IndustryResponse>> GetIndustry()
        {
            return await _dbContext.industries
                .Select(x => new IndustryResponse
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();
        }

    }
}

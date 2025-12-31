using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Portfolio;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PortfolioRepository : EFRepository<Portfolio>, IPortfolioRepository
    {

        private readonly HRDbContext _dbContext;

        public PortfolioRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PortfolioResponse>> GetAll(int UserId)
        {
            return await _dbContext.Portfolios
                .Where(x => x.CreatedBy == UserId && x.PortfolioStatus == 1)
                .OrderByDescending(d => d.Id)
                .Select(d => new PortfolioResponse
                {
                    Id = d.Id,
                    PortfolioName = d.PortfolioName,
                    PortfolioStatus = d.PortfolioStatus,
                })
                .ToListAsync();
        }
        public async Task<Portfolio> GetById(int Id)
        {
            return await _dbContext.Portfolios.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
    }
}

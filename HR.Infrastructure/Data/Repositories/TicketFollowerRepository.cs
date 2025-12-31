using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TicketFollowerRepository : EFRepository<TicketFollower>, ITicketFollowerRepository
    {

        private readonly HRDbContext _dbContext;

        public TicketFollowerRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TicketFollower> GetExistingFollower(int followerId, long ticketId)
        {
            return await _dbContext.TicketFollowers.Where(x=>x.FollowerID== followerId && x.TicketID==ticketId).FirstOrDefaultAsync();
          
        }
    }
}

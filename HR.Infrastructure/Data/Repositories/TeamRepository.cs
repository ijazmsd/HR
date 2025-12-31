using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.TeamResponse;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TeamRepository : EFRepository<Team>, ITeamRepository
    {

        private readonly HRDbContext _dbContext;

        public TeamRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TeamResponse>> GetAll(int UserId)
        {

            return await _dbContext.Teams.Where(x => x.CreatedBy == UserId && x.IsDeleted != true)
               .Select(t => new TeamResponse
               {
                   ID = t.ID,
                   Name = t.Name,
               }).ToListAsync();

        }
    }

}

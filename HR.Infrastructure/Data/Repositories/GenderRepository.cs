using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Gender;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class GenderRepository : EFRepository<Gender>, IGenderRepository
    {
        private readonly HRDbContext _dbContext;

        public GenderRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<GenderResponse>> GetAll(int userId)
        {
            return await _dbContext.Genders.Where(x => x.IsDeleted != true)
                .Select(x => new GenderResponse
                {
                    Id = x.Id,
                    GenderName = x.GenderName,

                }).ToListAsync();
        }
    }
}

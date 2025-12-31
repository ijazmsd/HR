using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Nationality;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class NationalityRepository : EFRepository<Nationality>, INationalityRepository
    {
        private readonly HRDbContext _dbContext;

        public NationalityRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<NationalityResponse>> GetAll(int UserId)
        {
            return await _dbContext.Nationalities.Where(x => x.IsDeleted != true)
                .Select(x => new NationalityResponse()
                {
                    Id = x.Id,
                    NationalityName = x.NationalityName,
                }).ToListAsync();
        }

        public async Task<Nationality> GetById(int Id)
        {
            return await _dbContext.Nationalities.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
    }
}

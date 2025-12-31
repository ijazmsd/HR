using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Shift;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class ShiftRepository : EFRepository<Shift>, IShiftRepository
    {

        private readonly HRDbContext _dbContext;

        public ShiftRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ShiftResponse>> GetAll(int UserId)
        {
            return await _dbContext.Shifts
                .Select(s => new ShiftResponse
                {
                    ID = s.ID,
                    Name = s.Name,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime
                }).ToListAsync();
        }

    }

}

using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Notification;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class NotificationSettingRepository : EFRepository<NotificationsSetting>, INotificationSettingRepository
    {

        private readonly HRDbContext _dbContext;

        public NotificationSettingRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<NotificationsSetting> GetById(int Id)
        {
            return await _dbContext.NotificationSettings.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<List<NotificationResponse>> GetAll(int UserId)
        {
            return await _dbContext.NotificationSettings.Where(x => x.CreatedBy == UserId)
                .Select(x => new NotificationResponse()
                {
                    Id = x.Id,
                    Name = x.Name,
                    Enabled = x.Enabled,
                    ShortDesc = x.ShortDesc,//this is description
                }).ToListAsync();
        }
    }
}

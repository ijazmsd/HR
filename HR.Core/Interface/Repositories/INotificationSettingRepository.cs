using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Notification;

namespace HR.Core.Interface.Repositories
{
    public interface INotificationSettingRepository : IAsyncRepository<NotificationsSetting>
    {
        Task<NotificationsSetting> GetById(int Id);
        Task<List<NotificationResponse>> GetAll(int UserId);
    }
}

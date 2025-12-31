using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Notification;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class NotificationSettingController : ApiBaseController
    {

        private readonly INotificationSettingRepository _notificationSettingRepository;
        private readonly IMapper _mapper;

        public NotificationSettingController(
            INotificationSettingRepository notificationSettingRepository,
            IMapper mapper
            )
        {
            _notificationSettingRepository = notificationSettingRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] NotificationRequest notificationRequest)
        {
            try
            {
                NotificationsSetting notification;
                notification = _mapper.Map<NotificationsSetting>(notificationRequest);
                if (notification.Id > 0)
                {
                    notification = await _notificationSettingRepository.GetById(notificationRequest.Id);
                    notification.Enabled = notificationRequest.Enabled;
                    notification.UpdatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _notificationSettingRepository.UpdateAsync(notification);
                }
                else
                {
                    notification.CreatedBy = UserId;
                    notification.Status = 1;
                    notification.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _notificationSettingRepository.AddAsync(notification);
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _notificationSettingRepository.GetAll(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int Id)
        {
            try
            {
                var notification = await _notificationSettingRepository.GetById(Id);
                if (notification != null)
                {
                    notification.DeleteDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _notificationSettingRepository.UpdateAsync(notification);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "notification not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

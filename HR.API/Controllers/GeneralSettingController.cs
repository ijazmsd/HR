using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.GeneralSetting;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class GeneralSettingController : ApiBaseController
    {

        private readonly IGeneralSettingRepository _generalSettingRepository;
        private readonly IMapper _mapper;
        private readonly IIndustryRepository _iindustryRepository;

        public GeneralSettingController(
            IGeneralSettingRepository generalSettingRepository,
            IMapper mapper,
             IIndustryRepository industryRepository
            )
        {
            _generalSettingRepository = generalSettingRepository;
            _mapper = mapper;
            _iindustryRepository = industryRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] GeneralSettingRequest generalSettingRequest)
        {
            try
            {
                CrmgeneralSettings generalSetting;
                generalSetting = _mapper.Map<CrmgeneralSettings>(generalSettingRequest);
                if (generalSetting.Id > 0)
                {
                    generalSetting = await _generalSettingRepository.GetById(generalSettingRequest.Id);
                    generalSetting.Name = generalSettingRequest.Name?? generalSetting.Name;
                    generalSetting.LanguageId = generalSettingRequest.LanguageId?? generalSetting.LanguageId;
                    generalSetting.TimeZoneId = generalSettingRequest.TimeZoneId ?? generalSetting.TimeZoneId;
                    generalSetting.TimeFormat = generalSettingRequest.TimeFormat?? generalSetting.TimeFormat;
                    generalSetting.CareerSiteManagerId = generalSettingRequest.CareerSiteManagerId ?? generalSetting.CareerSiteManagerId;
                    generalSetting.IndustryId = generalSettingRequest.IndustryId ?? generalSetting.IndustryId;
                    generalSetting.Status = generalSettingRequest.Status ?? generalSetting.Status;
                    await _generalSettingRepository.UpdateAsync(generalSetting);
                }
                else
                {
                    generalSetting.CreatedBy = UserId;
                    generalSetting.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    generalSetting.IsDeleted = false;
                    generalSetting.Status= (int)GeneralSettingStatus.Active;
                    await _generalSettingRepository.AddAsync(generalSetting);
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
                var response = await _generalSettingRepository.GetAll(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpGet("GetIndustry")]
        public async Task<IActionResult> GetIndustry()
        {
            try
            {
                var response = await _iindustryRepository.GetIndustry();
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] int Id)
        {
            try
            {
                var response = await _generalSettingRepository.GetById(Id);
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
                var generalSetting = await _generalSettingRepository.GetById(Id);
                if (generalSetting != null)
                {
                    generalSetting.IsDeleted = true;
                    generalSetting.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _generalSettingRepository.UpdateAsync(generalSetting);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "generalSetting not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}

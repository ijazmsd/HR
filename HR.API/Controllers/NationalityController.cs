using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Nationality;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class NationalityController : ApiBaseController
    {
        private readonly INationalityRepository _nationalityRepository;
        private readonly IMapper _mapper;
        public NationalityController(
        INationalityRepository nationalityRepository,
        IMapper mapper
        )
        {
            _nationalityRepository = nationalityRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] NationalityRequest nationalityRequest)
        {
            try
            {
                Nationality nationality;
                nationality = _mapper.Map<Nationality>(nationalityRequest);
                if (nationality.Id > 0)
                {
                    nationality = await _nationalityRepository.GetById(nationalityRequest.Id);
                    nationality.NationalityName = nationalityRequest.NationalityName;
                    nationality.ModifiedBy = UserId;
                    nationality.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _nationalityRepository.UpdateAsync(nationality);
                }
                else
                {
                    nationality.CreatedBy = UserId;
                    nationality.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _nationalityRepository.AddAsync(nationality);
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
                var response = await _nationalityRepository.GetAll(UserId);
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
                var nationality = await _nationalityRepository.GetByIdAsync(Id);
                if (nationality != null)
                {
                    nationality.IsDeleted = true;
                    nationality.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _nationalityRepository.UpdateAsync(nationality);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "Nationality not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

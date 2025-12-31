using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Gender;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class GenderController : ApiBaseController
    {
        private readonly IGenderRepository _genderRepository;
        private readonly IMapper _mapper;

        public GenderController(
            IGenderRepository genderRepository,
            IMapper mapper
            )
        {
            _genderRepository = genderRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] GenderRequest genderRequest)
        {
            try
            {
                Gender gender;
                gender = _mapper.Map<Gender>(genderRequest);
                if (gender.Id > 0)
                {
                    gender = await _genderRepository.GetByIdAsync(genderRequest.Id);
                    gender.GenderName = genderRequest.GenderName;
                    gender.ModifiedBy = UserId;
                    gender.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _genderRepository.UpdateAsync(gender);
                }
                else
                {
                    gender.CreatedBy = UserId;
                    gender.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _genderRepository.AddAsync(gender);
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
                var response = await _genderRepository.GetAll(UserId);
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
                var gender = await _genderRepository.GetByIdAsync(Id);
                if (gender != null)
                {
                    gender.IsDeleted = true;
                    gender.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _genderRepository.UpdateAsync(gender);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "gender not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

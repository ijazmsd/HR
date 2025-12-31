using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Shift;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class ShiftController : ApiBaseController
    {

        private readonly IShiftRepository _shiftRepository;
        private readonly IMapper _mapper;

        public ShiftController(
            IShiftRepository shiftRepository,
            IMapper mapper
            )
        {
            _shiftRepository = shiftRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] ShiftRequest request)
        {
            try
            {
                if (request.ID > 0)
                {
                    Shift team = await _shiftRepository.GetByIdAsync(request.ID);
                    team.Name = request.Name;
                    team.StartTime = request.StartTime;
                    team.EndTime = request.EndTime;
                    team.ModifiedBy = UserId;
                    team.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _shiftRepository.UpdateAsync(team);
                }
                else
                {
                    Shift team = _mapper.Map<Shift>(request);
                    team.CreatedBy = UserId;
                    team.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _shiftRepository.AddAsync(team);
                }
                return Ok(new SharedResponse(true, 200, "Success"));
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
                var response = await _shiftRepository.GetAll(UserId);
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
                var response = await _shiftRepository.GetByIdAsync(Id);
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
                var shift = await _shiftRepository.GetByIdAsync(Id);
                if (shift != null)
                {
                    shift.IsDeleted = true;
                    shift.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _shiftRepository.UpdateAsync(shift);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "shift not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }

}

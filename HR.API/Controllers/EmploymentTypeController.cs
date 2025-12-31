using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.EmploymentType;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class EmploymentTypeController : ApiBaseController
    {
        private readonly IEmploymentTypeRepository _employmentTypeRepository;
        private readonly IMapper _mapper;
        public EmploymentTypeController(IEmploymentTypeRepository employmentTypeRepository,
            IMapper mapper)
        {
            _employmentTypeRepository = employmentTypeRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] EmploymentTypeRequest employmentTypeRequest)
        {
            try
            {
                EmploymentType employmentType;
                employmentType = _mapper.Map<EmploymentType>(employmentTypeRequest);
                if (employmentTypeRequest.Id > 0)
                {
                    employmentType = await _employmentTypeRepository.GetByIdAsync(employmentTypeRequest.Id);
                    employmentType.EmployeeType = employmentTypeRequest.EmployeeType;
                    employmentType.ModifiedBy = UserId;
                    employmentType.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _employmentTypeRepository.UpdateAsync(employmentType);
                }
                else
                {
                    employmentType.CreatedBy = UserId;
                    employmentType.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    employmentType.IsDeleted = false;
                    await _employmentTypeRepository.AddAsync(employmentType);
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
                var response = await _employmentTypeRepository.GetAll(UserId);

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
                var response = await _employmentTypeRepository.GetByIdAsync(Id);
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
                var employmentType = await _employmentTypeRepository.GetByIdAsync(Id);

                if (employmentType != null)
                {
                    employmentType.IsDeleted = true;
                    employmentType.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _employmentTypeRepository.UpdateAsync(employmentType);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "employmentType not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }

}

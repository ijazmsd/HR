using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Request.Emp_oyeeRole;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{

    public class EmployeeRoleController : ApiBaseController
    {
        private readonly IEmployeeRoleRepository _employeeRoleRepository;
        private readonly IMapper _mapper;
        public EmployeeRoleController(
        IEmployeeRoleRepository employeeRoleRepository,
        IMapper mapper
        )
        {
            _employeeRoleRepository = employeeRoleRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] EmployeeRoleRequest employeeRoleRequest)
        {
            try
            {
                EmployeeRole employeeRole;
                employeeRole = _mapper.Map<EmployeeRole>(employeeRoleRequest);
                if (employeeRoleRequest.Id > 0)
                {
                    employeeRole = await _employeeRoleRepository.GetByIdAsync(employeeRoleRequest.Id);
                    employeeRole.Name = employeeRoleRequest.Name;
                    await _employeeRoleRepository.UpdateAsync(employeeRole);
                }
                else
                {
                    employeeRole.CreatedBy = UserId;
                    employeeRole.CreatedDate = DateTime.Now;
                    await _employeeRoleRepository.AddAsync(employeeRole);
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
                var response = await _employeeRoleRepository.GetAll(UserId);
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
                var employeeRole = await _employeeRoleRepository.GetByIdAsync(Id);

                if (employeeRole != null)
                {
                    employeeRole.IsDeleted = true;
                    employeeRole.DeletedDate = DateTime.Now;
                    await _employeeRoleRepository.UpdateAsync(employeeRole);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "employeeRole not found", null));
                }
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
                var response = await _employeeRoleRepository.GetByIdAsync(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

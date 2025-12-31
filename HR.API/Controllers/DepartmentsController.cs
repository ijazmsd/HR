using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Department;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class DepartmentController : ApiBaseController
    {

        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentController(
            IDepartmentRepository departmentRepository,
            IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] DepartmentRequest departmentRequest)
        {
            try
            {
                Department department;
                department = _mapper.Map<Department>(departmentRequest);
                if (departmentRequest.Id > 0)
                {
                    department = await _departmentRepository.GetById(departmentRequest.Id);
                    department.Name = departmentRequest.Name;
                    department.WelcomeMessage = departmentRequest.WelcomeMessage;
                    department.DepartmentManagerId = departmentRequest.DepartmentManagerId;
                    await _departmentRepository.UpdateAsync(department);
                }
                else
                {
                    department.CreatedBy = UserId;
                    department.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    department.Status = 0;
                    await _departmentRepository.AddAsync(department);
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
                var response = await _departmentRepository.GetAll(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetDepartmentManager")]
        public async Task<IActionResult> GetDepartmentManager()
        {
            try
            {
                var response = await _departmentRepository.GetDepartmentManager(UserId);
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
                var department = await _departmentRepository.GetById(Id);

                if (department != null)
                {
                    department.IsDeleted = true;
                    department.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _departmentRepository.UpdateAsync(department);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "Department not found", null));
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
                var response = await _departmentRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}

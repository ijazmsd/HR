using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Interface.Repositories;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class TeamEmployeeController : ApiBaseController
    {

        private readonly ITeamEmployeeRepository _teamEmployeeRepository;
        private readonly IMapper _mapper;

        public TeamEmployeeController(
            ITeamEmployeeRepository teamEmployeeRepository,
            IMapper mapper
            )
        {
            _teamEmployeeRepository = teamEmployeeRepository;
            _mapper = mapper;
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] EmployeeFilterRequest? employeeFilterRequest)
        {
            try
            {
                var response = await _teamEmployeeRepository.GetAll(Convert.ToInt32(UserId), employeeFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] long Id)
        {
            try
            {
                var response = await _teamEmployeeRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetUnclassifiedEmployees")]
        public async Task<IActionResult> GetUnclassifiedEmployees(EmployeeFilterRequest employeeFilterRequest)
        {
            try
            {
                var response = await _teamEmployeeRepository.GetUnclassifiedEmployees(Convert.ToInt32(UserId), employeeFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetTeamLeads")]
        public async Task<IActionResult> GetTeamLeads()
        {
            try
            {
                var response = await _teamEmployeeRepository.GetTeamLeads(Convert.ToInt32(UserId));
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

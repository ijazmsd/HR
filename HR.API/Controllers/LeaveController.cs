using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.Leave;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{

    public class LeaveController : ApiBaseController
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public LeaveController(
           IUserRepository userRepository,
            IMapper mapper,
            IConfiguration configuration,
            ILeaveRequestRepository leaveRequestRepository
           )
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _leaveRequestRepository = leaveRequestRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] EmployeeLeaveRequest employeeLeaveRequest)
        {
            try
            {
                LeaveRequest leaveRequest = _mapper.Map<LeaveRequest>(employeeLeaveRequest);

                if (employeeLeaveRequest.Id > 0)
                {
                    LeaveRequest existingLeaveRequest = await _leaveRequestRepository.GetById(employeeLeaveRequest.Id);
                    if (existingLeaveRequest != null)
                    {
                        existingLeaveRequest.EmployeeId = leaveRequest.EmployeeId;
                        existingLeaveRequest.LeaveTypeId = leaveRequest.LeaveTypeId;
                        existingLeaveRequest.StartDate = leaveRequest.StartDate;
                        existingLeaveRequest.EndDate = leaveRequest.EndDate;
                        existingLeaveRequest.TotalDays = leaveRequest.TotalDays;
                        existingLeaveRequest.Reason = leaveRequest.Reason;
                        existingLeaveRequest.ModifiedBy = UserId;
                        existingLeaveRequest.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        await _leaveRequestRepository.UpdateAsync(existingLeaveRequest);
                    }
                    else
                    {
                        return Ok(new SharedResponse(false, 404, "Leave request not found", null));
                    }
                }
                else
                {
                    leaveRequest.RequestDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    leaveRequest.Status = (int)LeaveRequestStatus.Pending;
                    leaveRequest.CreatedBy = UserId;
                    leaveRequest.EmployeeId = UserId;
                    leaveRequest.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _leaveRequestRepository.AddAsync(leaveRequest);
                }

                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] LeaveFilterRequest? leaveFilterRequest)
        {
            try
            {
                var response = await _leaveRequestRepository.GetAll(Convert.ToInt32(UserId), leaveFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAllLeaveForAdminAndOwner")]
        public async Task<IActionResult> GetAllLeaveForAdminAndOwner([FromBody] LeaveFilterRequest? leaveFilterRequest)
        {
            try
            {
                var response = await _leaveRequestRepository.GetAllLeaveForAdminAndOwner(Convert.ToInt32(UserId), leaveFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromBody] int Id)
        {
            try
            {
                var response = await _leaveRequestRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }


        [HttpGet("GetTotalLeaveTaken")]
        public async Task<IActionResult> GetTotalLeaveTaken()
        {
            try
            {
                var response = await _leaveRequestRepository.GetTotalLeaveTaken(Convert.ToInt32(UserId));
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetLeaveBalance")]
        public async Task<IActionResult> GetLeaveBalance([FromBody] long leaveTypeId)
        {
            try
            {
                var response = await _leaveRequestRepository.GetLeaveBalance(Convert.ToInt32(UserId), leaveTypeId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}

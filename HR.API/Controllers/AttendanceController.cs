using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Attendance;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class AttendanceController : ApiBaseController
    {

        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IMapper _mapper;

        public AttendanceController(
            IAttendanceRepository attendanceRepository,
            IMapper mapper
            )
        {
            _attendanceRepository = attendanceRepository;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] AttendanceRequest attendanceRequest)
        {
            try
            {
                Attendance attendance;
                attendance = _mapper.Map<Attendance>(attendanceRequest);
                attendance.CreatedBy = UserId;
                attendance.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                attendance.IsDeleted = false;
                await _attendanceRepository.AddAsync(attendance);

                return Ok(new SharedResponse(true, 200, "Success"));

            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }

        }
        [HttpPost("ClockInClockOut")]
        public async Task<IActionResult> ClockInClockOut([FromBody] AttendanceRequest attendanceRequest)
        {
            try
            {
                if (attendanceRequest.ClockIn != null)
                {
                    // Handle Clock In
                    var existingAttendance = await _attendanceRepository
                        .GetByEmployeeIdAndDate(UserId, attendanceRequest.Date);

                    if (existingAttendance != null)
                    {
                        return Ok(new SharedResponse(false, 400, "Clock-in already recorded for today.", null));
                    }

                    var attendance = _mapper.Map<Attendance>(attendanceRequest);
                    attendance.CreatedBy = UserId;
                    attendance.EmployeeID = UserId;
                    attendance.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    attendance.IsDeleted = false;

                    await _attendanceRepository.AddAsync(attendance);
                }
                else if (attendanceRequest.ClockOut != null)
                {
                    // Handle Clock Out
                    var existingAttendance = await _attendanceRepository
                        .GetByEmployeeIdAndDate(attendanceRequest.EmployeeID, attendanceRequest.Date);

                    if (existingAttendance == null)
                    {
                        return Ok(new SharedResponse(false, 400, "No clock-in record found for today.", null));
                    }

                    existingAttendance.ClockOut = attendanceRequest.ClockOut;
                    existingAttendance.ModifiedBy = UserId;
                    existingAttendance.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");

                    await _attendanceRepository.UpdateAsync(existingAttendance);
                }
                else
                {
                    return Ok(new SharedResponse(false, 400, "Invalid request. Please provide ClockIn or ClockOut time.", null));
                }

                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] AttendanceFilterRequest? attendanceFilterRequest)
        {
            try
            {
                var response = await _attendanceRepository.GetAll(UserId, attendanceFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}

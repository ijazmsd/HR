using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Team;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class TeamController : ApiBaseController
    {

        private readonly ITeamRepository _teamRepository;
        private readonly ITeamEmployeeRepository _teamEmployeeRepository;
        private readonly IMapper _mapper;

        public TeamController(
            ITeamRepository teamRepository,
            ITeamEmployeeRepository teamEmployeeRepository,
            IMapper mapper
            )
        {
            _teamRepository = teamRepository;
            _teamEmployeeRepository = teamEmployeeRepository;
            _mapper = mapper;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] TeamRequest request)
        {
            try
            {
                Team team;
                if (request.ID > 0)
                {
                    team = await _teamRepository.GetByIdAsync(request.ID);
                    team.Name = request.Name ?? team.Name;
                    team.ShiftID = request.ShiftID;
                    team.TeamLeadID = request.TeamLeadID;
                    team.ModifiedBy = UserId;
                    team.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _teamRepository.UpdateAsync(team);
                }
                else
                {
                    team = _mapper.Map<Team>(request);
                    team.CreatedBy = UserId;
                    team.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    team.IsDeleted = false;
                    await _teamRepository.AddAsync(team);
                }
                if (request.SelectedEmployeeId != null && request.SelectedEmployeeId.Any())
                {
                    foreach (var employeeId in request.SelectedEmployeeId)
                    {
                        var existingTeamEmployee = await _teamEmployeeRepository.GetExistingTeamEmployee(team.ID, employeeId);
                        if (existingTeamEmployee != null)
                        {
                            existingTeamEmployee.IsActive = team.IsActive;
                            existingTeamEmployee.ModifiedBy = UserId;
                            existingTeamEmployee.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            if (!team.IsActive)
                            {
                                team.IsDeleted = true;
                                team.DeletedBy = UserId;
                                team.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            }
                            await _teamEmployeeRepository.UpdateAsync(existingTeamEmployee);
                        }
                        else
                        {
                            var teamEmployee = new TeamEmployee
                            {
                                TeamID = Convert.ToInt32(team.ID),
                                EmployeeID = employeeId,
                                IsActive = true,
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                                IsDeleted = false
                            };
                            await _teamEmployeeRepository.AddAsync(teamEmployee);
                        }
                    }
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
                var response = await _teamRepository.GetAll(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }

}

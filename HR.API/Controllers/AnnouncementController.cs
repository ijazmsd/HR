using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Extentions;
using HR.Shared.Request.Announcement;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class AnnouncementController : ApiBaseController
    {

        private readonly IAnnouncementRepository _announcementRepository;
        private readonly ITeamRepository _teamRepository;
      
        private readonly IMapper _mapper;

        public AnnouncementController(
            IAnnouncementRepository announcementRepository,
            IMapper mapper, ITeamRepository teamRepository
            )
        {
            _announcementRepository = announcementRepository;
            _mapper = mapper;
            _teamRepository = teamRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] AccouncementRequest request)
        {
            try
            {
                Announcement announcement;
                if (request.ID > 0)
                {
                    announcement = await _announcementRepository.GetByIdAsync(request.ID);
                    announcement.ID = request.ID;
                    announcement.Title = request.Title;
                    announcement.Description = request.Description;
                    announcement.TeamID = request.TeamID;
                    announcement.StartDate = request.StartDate;
                    announcement.EndDate = request.EndDate;
                    announcement.ModifiedBy = UserId;
                    announcement.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _announcementRepository.UpdateAsync(announcement);
                }
                else
                {
                    announcement = _mapper.Map<Announcement>(request);
                    announcement.CreatedBy = UserId;
                    announcement.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    announcement.IsDeleted = false;
                    if (request.TeamID == 0)
                    {
                        // If TeamID is 0, the announcement is for all teams
                        var teams = await _teamRepository.ListAllAsync();
                        foreach (var team in teams)
                        {
                            // Create a new announcement for each team
                            var teamAnnouncement = new Announcement
                            {
                                Title = request.Title,
                                Description = request.Description,
                                StartDate = request.StartDate,
                                EndDate = request.EndDate,
                                TeamID = team.ID,  // Assign the team ID from the current team
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                                IsDeleted = false
                            };

                            // Do not set the ID; the database will handle it
                            await _announcementRepository.AddAsync(teamAnnouncement);
                        }
                    }
                    else
                    {
                        announcement.TeamID = request.TeamID;
                        await _announcementRepository.AddAsync(announcement);
                    }
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] AccouncementFilterRequest? accouncementFilterRequest)
        {
            try
            {
                var response = await _announcementRepository.GetAll(UserId, accouncementFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetForDashboard")]
        public async Task<IActionResult> GetForDashboard()
        {
            try
            {
                var response = await _announcementRepository.GetForDashboard(UserId);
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
                var response = await _announcementRepository.GetByIdAsync(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetTeamByAnnouncementId")]
        public async Task<IActionResult> GetTeamByAnnouncementId([FromBody] long Id)
        {
            try
            {
                var response = await _announcementRepository.GetTeamByAnnouncementId(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] long Id)
        {
            try
            {
                var announcement = await _announcementRepository.GetByIdAsync(Id);
                if (announcement != null)
                {
                    announcement.DeletedBy = UserId;
                    announcement.IsDeleted = true;
                    announcement.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _announcementRepository.UpdateAsync(announcement);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "announcement not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}

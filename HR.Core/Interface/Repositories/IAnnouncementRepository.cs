using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Announcement;
using HR.Shared.Response.Announcement;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IAnnouncementRepository : IAsyncRepository<Announcement>
    {
        Task<PaginationResponse> GetAll(int UserId, AccouncementFilterRequest? accouncementFilterRequest);

        Task<List<AnnouncementResponse>> GetForDashboard(int UserId);
        Task<Team> GetTeamByAnnouncementId(long announcementId);

    }
}

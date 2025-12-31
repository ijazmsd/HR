using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.TeamResponse;

namespace HR.Core.Interface.Repositories
{
    public interface ITeamRepository : IAsyncRepository<Team>
    {
        Task<List<TeamResponse>> GetAll(int UserId);
    }
}

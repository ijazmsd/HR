using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface ITicketFollowerRepository : IAsyncRepository<TicketFollower>
    {
        Task<TicketFollower> GetExistingFollower(int followerId, long ticketId);
    }
}

using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Ticket;
using HR.Shared.Response.Shared;
using HR.Shared.Response.Ticket;

namespace HR.Core.Interface.Repositories
{
    public interface ITicketRepository : IAsyncRepository<Ticket>
    {
        Task<PaginationResponse> GetAll(int UserId,TicketFilterRequest? ticket);
        Task<TicketDetailResponse> GetById(long? Id);
    }
}

using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.TicketComment;

namespace HR.Core.Interface.Repositories
{
    public interface ITicketCommentRepository : IAsyncRepository<TicketComment>
    {
        Task <List<TicketCommentResponse>> GetAllComment(long ticketId);
    }
}

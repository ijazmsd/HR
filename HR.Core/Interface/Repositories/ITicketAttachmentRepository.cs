using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface ITicketAttachmentRepository : IAsyncRepository<TicketAttachment>
    {
        Task<TicketAttachment> GetByTicketId(long ticketId);
    }
}

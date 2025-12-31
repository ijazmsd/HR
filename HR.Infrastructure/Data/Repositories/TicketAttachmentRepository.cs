using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TicketAttachmentRepository : EFRepository<TicketAttachment>, ITicketAttachmentRepository
    {

        private readonly HRDbContext _dbContext;

        public TicketAttachmentRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<TicketAttachment> GetByTicketId(long ticketId)
        {
            return _dbContext.TicketAttachments.Where(x=>x.TicketID==ticketId).FirstOrDefaultAsync();
        }
    }
}

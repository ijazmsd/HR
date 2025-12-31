using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.TicketComment;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TicketCommentRepository : EFRepository<TicketComment>, ITicketCommentRepository
    {

        private readonly HRDbContext _dbContext;

        public TicketCommentRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TicketCommentResponse>> GetAllComment(long ticketId)
        {
            var query = from comment in _dbContext.TicketComments
                        join attachment in _dbContext.TicketCommentAttachments on comment.ID equals attachment.TicketCommentID into attachments
                        from attachment in attachments.DefaultIfEmpty()
                        join employee in _dbContext.Employees on comment.CreatedBy equals Convert.ToInt32(employee.EmployeeId) into employees
                        from employee in employees.DefaultIfEmpty()
                        where comment.TicketID == ticketId && comment.IsDeleted != true
                        select new TicketCommentResponse
                        {
                            Comments = comment.Comments,
                            CreatedByName = employee != null ? $"{employee.FirstName} {employee.LastName}" : "",
                            CreatedDateTime = comment.CreatedDate,
                            Attachment = attachment != null ? attachment.Attachment : "",
                        };

            return await query.ToListAsync();
        }
    }
}

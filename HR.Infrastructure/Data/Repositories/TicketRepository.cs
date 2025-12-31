using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.Ticket;
using HR.Shared.Response.Shared;
using HR.Shared.Response.Ticket;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TicketRepository : EFRepository<Ticket>, ITicketRepository
    {

        private readonly HRDbContext _dbContext;

        public TicketRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginationResponse> GetAll(int UserId, TicketFilterRequest? ticketFilterRequest)
        {
            var query = from ticket in _dbContext.Tickets
                        join employee in _dbContext.Employees on ticket.AssigneeID equals Convert.ToInt32(employee.EmployeeId) into employees
                        from employee in employees.DefaultIfEmpty()
                        join follower in _dbContext.TicketFollowers on ticket.ID equals follower.TicketID into followers
                        from follower in followers.DefaultIfEmpty()
                        where (string.IsNullOrEmpty(ticketFilterRequest.EmployeeName) || $"{employee.FirstName} {employee.LastName}" == ticketFilterRequest.EmployeeName)
                        && (string.IsNullOrEmpty(ticketFilterRequest.Priority) || ticket.Priority == ticketFilterRequest.Priority)
                        && (ticketFilterRequest.TicketStatus == null || ticket.TicketStatus == ticketFilterRequest.TicketStatus)
                        && (ticketFilterRequest.FromDate == null || ticket.CreatedDate >= ticketFilterRequest.FromDate)
                        && (ticketFilterRequest.ToDate == null || ticket.CreatedDate <= ticketFilterRequest.ToDate)
                        && ticket.IsDeleted != true
                        && (ticket.CreatedBy == UserId || follower.FollowerID == UserId || ticket.AssigneeID == UserId)
                        select new TicketResponse
                        {
                            TicketId = ticket.ID,
                            Subject = ticket.Title,
                            Priority = ticket.Priority,
                            TicketStatus = ticket.TicketStatus,
                            CreateDate = ticket.CreatedDate,
                            LastReplay = ticket.ModifiedDate,
                            AssignedName = employee != null ? $"{employee.FirstName} {employee.LastName}" : ""
                        };

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(ticketFilterRequest?.PageSize ?? 10));
            var paginatedData = await query.Skip((ticketFilterRequest?.PageNumber - 1 ?? 0) * (ticketFilterRequest?.PageSize ?? 10)).Take(ticketFilterRequest?.PageSize ?? 10).ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = ticketFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = ticketFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<TicketDetailResponse> GetById(long? Id)
        {
            var query = from ticket in _dbContext.Tickets
                        join attachment in _dbContext.TicketAttachments on ticket.ID equals attachment.TicketID into attachments
                        from attachment in attachments.DefaultIfEmpty()
                        join employee in _dbContext.Employees on ticket.AssigneeID equals Convert.ToInt32(employee.EmployeeId) into employees
                        from employee in employees.DefaultIfEmpty()
                        where ticket.ID == Id
                        select new TicketDetailResponse
                        {
                            TicketStatus = ticket.TicketStatus,
                            CreatedByName = employee != null ? $"{employee.FirstName} {employee.LastName}" : "",
                            CreatedDate = ticket.CreatedDate,
                            Priority = ticket.Priority,
                            Description = ticket.Description,
                            Attachment = attachment != null ? attachment.Attachment : "",
                        };

            return await query.FirstOrDefaultAsync();
        }
    }
}

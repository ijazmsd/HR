using DocumentFormat.OpenXml.Spreadsheet;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.Announcement;
using HR.Shared.Response.Announcement;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class AnnouncementRepository : EFRepository<Announcement>, IAnnouncementRepository
    {

        private readonly HRDbContext _dbContext;

        public AnnouncementRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginationResponse> GetAll(int UserId, AccouncementFilterRequest? accouncementFilterRequest)
        {
            var query = (from a in _dbContext.Announcements
                         join t in _dbContext.Teams on a.TeamID equals t.ID into teamJoin
                         from team in teamJoin.DefaultIfEmpty()
                         join te in _dbContext.TeamEmployees on team.ID equals te.TeamID into teamEmployeeJoin
                         from teamEmployee in teamEmployeeJoin.DefaultIfEmpty()
                         where !a.IsDeleted
                         && (a.CreatedBy == UserId
                             || (teamEmployee.EmployeeID == UserId && a.TeamID == teamEmployee.TeamID))  
                         orderby a.CreatedDate descending
                         select new AnnouncementResponse
                         {
                             ID = a.ID,
                             Title = a.Title,
                             Description = a.Description,
                             StartDate = a.StartDate,
                             EndDate = a.EndDate,
                             TeamName = a.TeamID == 0 ? "All Employees" : team.Name,
                             TeamID = a.TeamID
                         }).Distinct();

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(accouncementFilterRequest?.PageSize ?? 10));
            var paginatedData = await query
                                    .Skip((accouncementFilterRequest?.PageNumber - 1 ?? 0) * (accouncementFilterRequest?.PageSize ?? 10))
                                    .Take(accouncementFilterRequest?.PageSize ?? 10)
                                    .ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = accouncementFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = accouncementFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<List<AnnouncementResponse>> GetForDashboard(int UserId)
        {
            DateTime currentDate = DateTime.Today;
            var userRole = await _dbContext.Roles.Where(r => r.Id == UserId).Select(r => r.Name).FirstOrDefaultAsync();
            var getLoginUserCreatedById = await _dbContext.Users.Where(x => x.Id == UserId).Select(x => x.CreatedBy).FirstOrDefaultAsync();

            var query = from t in _dbContext.Teams
                        join a in _dbContext.Announcements on t.ID equals a.TeamID into announcements
                        from announcement in announcements.DefaultIfEmpty()
                        join employee in _dbContext.Employees on announcement.CreatedBy equals Convert.ToInt32(employee.EmployeeId) into employee
                        where !t.IsDeleted && (userRole == "Admin" || userRole == "HR") ?
                                  (announcement.CreatedBy == UserId) :
                                  (announcement.CreatedBy == getLoginUserCreatedById)
                        && (announcement.StartDate <= currentDate && announcement.EndDate >= currentDate
                        || announcement.StartDate == currentDate && announcement.EndDate == currentDate)
                        select new AnnouncementResponse
                        {
                            ID = announcement.ID,
                            Title = announcement != null ? announcement.Title : "",
                            Description = announcement != null ? announcement.Description : "",
                            StartDate = announcement.StartDate,
                            EndDate = announcement.EndDate,
                            TeamName = t.Name
                        };

            return await query.ToListAsync();
        }

        public async Task<Team> GetTeamByAnnouncementId(long announcementId)
        {
            var query = from a in _dbContext.Announcements
                        join t in _dbContext.Teams on a.TeamID equals t.ID
                        where a.ID == announcementId
                        select t;

            return await query.FirstOrDefaultAsync();
        }
    }

}

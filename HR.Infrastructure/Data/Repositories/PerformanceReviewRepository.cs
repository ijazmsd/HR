using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Extentions;
using HR.Shared.Request.PerformanceReview;
using HR.Shared.Request.Ticket;
using HR.Shared.Response.PerformanceReview;
using HR.Shared.Response.PerformanceReviewAnswer;
using HR.Shared.Response.PerformanceReviewEmployee;
using HR.Shared.Response.PerformanceReviewQuestion;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PerformanceReviewRepository : EFRepository<PerformanceReview>, IPerformanceReviewRepository
    {

        private readonly HRDbContext _dbContext;
        private readonly IUserRepository _userRepository;
        public PerformanceReviewRepository(HRDbContext dbContext, IUserRepository userRepository) : base(dbContext)
        {
            _dbContext = dbContext;
            _userRepository = userRepository;
        }
        public async Task<PaginationResponse> GetAll(int UserId, PerformanceReviewFilterRequest performanceReviewFilterRequest)
        {
            var userrole = await _userRepository.GetUser(UserId);
            var role = userrole.Role;

            IQueryable<PerformanceReviewResponse> query;

            if (role == "Owner")
            {
                query = from pr in _dbContext.PerformanceReviews
                        join pre in _dbContext.PerformanceReviewEmployees on pr.ID equals pre.PerformanceReviewID into preGroup
                        from pre in preGroup.DefaultIfEmpty()
                        join e in _dbContext.Employees on pre.EmployeeID equals Convert.ToInt32(e.EmployeeId) into eGroup
                        from e in eGroup.DefaultIfEmpty()
                        where (string.IsNullOrEmpty(performanceReviewFilterRequest.EmployeeName) || $"{e.FirstName} {e.LastName}" == performanceReviewFilterRequest.EmployeeName)
                        && pr.IsDeleted != true
                        orderby pr.CreatedDate descending
                        select new PerformanceReviewResponse
                        {
                            PerformanceReviewID = pr.ID,
                            ReviewName = pr.Name,
                            BeginOn = pr.StartDate,
                            DueTo = pr.EndDate,
                            Status = pr.Status,
                            Reviewers = e.FirstName + " " + e.LastName,
                            ReviewerId = e.Id
                        };
            }
            else
            {
                // Show only reviews created by the admin for admins
                query = from pr in _dbContext.PerformanceReviews
                        join pre in _dbContext.PerformanceReviewEmployees on pr.ID equals pre.PerformanceReviewID into preGroup
                        from pre in preGroup.DefaultIfEmpty()
                        join e in _dbContext.Employees on pre.EmployeeID equals Convert.ToInt32(e.EmployeeId) into eGroup
                        from e in eGroup.DefaultIfEmpty()
                        where (string.IsNullOrEmpty(performanceReviewFilterRequest.EmployeeName) || $"{e.FirstName} {e.LastName}" == performanceReviewFilterRequest.EmployeeName)
                        && pr.IsDeleted != true
                        && (pr.CreatedBy == UserId || pre.EmployeeID == UserId)
                        orderby pr.CreatedDate descending
                        select new PerformanceReviewResponse
                        {
                            PerformanceReviewID = pr.ID,
                            ReviewName = pr.Name,
                            BeginOn = pr.StartDate,
                            DueTo = pr.EndDate,
                            Status = pr.Status,
                            Reviewers = e.FirstName + " " + e.LastName,
                            ReviewerId = Convert.ToInt32( e.EmployeeId)
                        };
            }

            var totalRecords = await query.CountAsync();
            var paginatedData = await query.Skip((performanceReviewFilterRequest?.PageNumber - 1 ?? 0) * (performanceReviewFilterRequest?.PageSize ?? 10))
                                           .Take(performanceReviewFilterRequest?.PageSize ?? 10)
                                           .ToListAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(performanceReviewFilterRequest?.PageSize ?? 10));

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = performanceReviewFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = performanceReviewFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<PerformanceReviewDetailsResponse> GetDetailById(long employeeId)
        {
            var query = from pr in _dbContext.PerformanceReviews
                        join prq in _dbContext.PerformanceReviewQuestions on pr.ID equals prq.PerformanceReviewID into prqGroup
                        from prq in prqGroup.DefaultIfEmpty()
                        join pra in _dbContext.PerformanceReviewAnswers on prq.ID equals pra.PerformanceReviewQuestionID into praGroup
                        from pra in praGroup.DefaultIfEmpty()
                        join pre in _dbContext.PerformanceReviewEmployees on pr.ID equals pre.PerformanceReviewID into preGroup
                        from pre in preGroup.DefaultIfEmpty()
                        join e in _dbContext.Employees on pre.EmployeeID equals Convert.ToInt32(e.EmployeeId) into empGroup
                        from e in empGroup.DefaultIfEmpty()
                        where pre.EmployeeID == employeeId
                        group new { pr, prq, pra, pre, e } by new { pr.ID, pr.Name, pr.StartDate, pr.EndDate, pr.Status, pr.PerformanceReviewTypeID } into g
                        select new PerformanceReviewDetailsResponse
                        {
                            PerformanceReviewID = g.Key.ID,
                            Name = g.Key.Name, // Review Name
                            StartDate = g.Key.StartDate,
                            EndDate = g.Key.EndDate,
                            PerformanceReviewTypeID = g.Key.PerformanceReviewTypeID,
                            Status = g.Key.Status,
                            Questions = g.Where(x => x.prq != null)
                                 .Select(x => new PerformanceReviewQuestionResponse
                                 {
                                     ID = x.prq.ID,
                                     Question = x.prq.Question
                                 }).Distinct().ToList(),
                            PerformanceReviewAnswer = g.Where(x => x.pra != null && !string.IsNullOrEmpty(x.pra.Answer))
                                                       .Select(x => new PerformanceReviewAnswerResponse
                                                       {
                                                           PerformanceReviewQuestionID = x.pra.PerformanceReviewQuestionID,
                                                           Answer = x.pra.Answer,
                                                           PerformanceReviewEmployeeID = x.pra.PerformanceReviewEmployeeID
                                                       }).Distinct().ToList(),
                            PerformanceReviewEmployee = g.Where(x => x.pre != null)
                                                         .Select(x => new PerformanceReviewEmployeeResponse
                                                         {

                                                             PerformanceReviewID = x.pr.ID,
                                                             EmployeeID = x.pre.EmployeeID,
                                                             TeamLeadComments = x.pre.TeamLeadComments,
                                                             EmployeeComments = x.pre.EmployeeComments,
                                                             HRComments = x.pre.HRComments
                                                         }).ToList(),
                            EmployeeName = g.Select(x => x.e != null ? x.e.FirstName + " " + x.e.LastName : null).FirstOrDefault()
                        };

            var result = await query.FirstOrDefaultAsync();

            if (result != null)
            {
                if (result.PerformanceReviewAnswer == null || !result.PerformanceReviewAnswer.Any())
                {
                    result.PerformanceReviewAnswer = null;
                }
                if (result.PerformanceReviewEmployee == null || !result.PerformanceReviewEmployee.Any())
                {
                    result.PerformanceReviewEmployee = null;
                }
            }

            return result;
        }

        public async Task<PerformanceReviewDetailsResponse> GetDetailByEmployeeId(long employeeId)
        {
            var query = from pr in _dbContext.PerformanceReviews
                        join prq in _dbContext.PerformanceReviewQuestions on pr.ID equals prq.PerformanceReviewID into prqGroup
                        from prq in prqGroup.DefaultIfEmpty()
                        join pra in _dbContext.PerformanceReviewAnswers on prq.ID equals pra.PerformanceReviewQuestionID into praGroup
                        from pra in praGroup.DefaultIfEmpty()
                        join pre in _dbContext.PerformanceReviewEmployees on pr.ID equals pre.PerformanceReviewID into preGroup
                        from pre in preGroup.DefaultIfEmpty()
                        join e in _dbContext.Employees on pre.EmployeeID equals Convert.ToInt32(e.EmployeeId) into empGroup
                        from e in empGroup.DefaultIfEmpty()
                        where pre.EmployeeID == employeeId
                        group new { pr, prq, pra, pre, e } by new { pr.ID, pr.Name, pr.StartDate, pr.EndDate, pr.Status, pr.PerformanceReviewTypeID } into g
                        select new PerformanceReviewDetailsResponse
                        {
                            PerformanceReviewID = g.Key.ID,
                            Name = g.Key.Name, // Review Name
                            StartDate = g.Key.StartDate,
                            EndDate = g.Key.EndDate,
                            PerformanceReviewTypeID = g.Key.PerformanceReviewTypeID,
                            Status = g.Key.Status,
                            Questions = g.Where(x => x.prq != null)
                                 .Select(x => new PerformanceReviewQuestionResponse
                                 {
                                     ID = x.prq.ID,
                                     Question = x.prq.Question
                                 }).Distinct().ToList(),
                            PerformanceReviewAnswer = g.Where(x => x.pra != null && !string.IsNullOrEmpty(x.pra.Answer))
                                                       .Select(x => new PerformanceReviewAnswerResponse
                                                       {
                                                           PerformanceReviewQuestionID = x.pra.PerformanceReviewQuestionID,
                                                           Answer = x.pra.Answer,
                                                           PerformanceReviewEmployeeID = x.pra.PerformanceReviewEmployeeID
                                                       }).Distinct().ToList(),
                            PerformanceReviewEmployee = g.Where(x => x.pre != null)
                                                         .Select(x => new PerformanceReviewEmployeeResponse
                                                         {

                                                             PerformanceReviewID = x.pr.ID,
                                                             EmployeeID = x.pre.EmployeeID,
                                                             TeamLeadComments = x.pre.TeamLeadComments,
                                                             EmployeeComments = x.pre.EmployeeComments,
                                                             HRComments = x.pre.HRComments
                                                         }).ToList(),
                            EmployeeName = g.Select(x => x.e != null ? x.e.FirstName + " " + x.e.LastName : null).FirstOrDefault()
                        };

            var result = await query.FirstOrDefaultAsync();

            if (result != null)
            {
                if (result.PerformanceReviewAnswer == null || !result.PerformanceReviewAnswer.Any())
                {
                    result.PerformanceReviewAnswer = null;
                }
                if (result.PerformanceReviewEmployee == null || !result.PerformanceReviewEmployee.Any())
                {
                    result.PerformanceReviewEmployee = null;
                }
            }

            return result;
        }
    }

}


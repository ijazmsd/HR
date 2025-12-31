using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Request.User;
using HR.Shared.Response;
using HR.Shared.Response.Shared;
using HR.Shared.Response.User;
using HR.Shared.Response.UsersSecurityQuestion;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class UserRepository : EFRepository<User>, IUserRepository
    {

        private readonly HRDbContext _dbContext;

        public UserRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserResponse> GetAccountSetting(int UserId)
        {
            var query = from u in _dbContext.Users
                        join r in _dbContext.Roles on u.RoleId equals r.Id into roleGroup
                        from role in roleGroup.DefaultIfEmpty()
                        where u.Id == UserId
                        select new UserResponse
                        {
                            Id = u.Id,
                            PhoneNumber = u.PhoneNumber,
                            Email = u.Email,
                            ImageUrl = u.ImageUrl,
                            ProfileCoverImageUrl = u.ProfileCoverImageUrl,
                            LanguageId = u.LanguageId ?? _dbContext.Languages.Select(l => l.Id).FirstOrDefault(),
                            FirstName = u.FirstName,
                            LastName = u.LastName,
                            Role = role != null ? role.Name : null
                        };
            return await query.FirstOrDefaultAsync();
        }

        public async Task<User> GetByUsernameAsync(string Username)
        {
            return await _dbContext.Users.Where(u => u.Username == Username).FirstOrDefaultAsync();
        }

        public async Task<string> GetRoleAsync(int? ID)
        {
            return (await _dbContext.Roles.Where(r => r.Id == ID).FirstOrDefaultAsync())?.Name ?? "";
        }
        public async Task<List<Role>> GetAllRoles()
        {
            return await _dbContext.Roles.ToListAsync();
        }

        public async Task<User> GetUserById(int UserId)
        {
            return await _dbContext.Users.Where(x => x.Id == UserId).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByEmail(string Email)
        {
            return await _dbContext.Users.Where(x => x.Email == Email).FirstOrDefaultAsync();
        }

        public async Task<List<UserSecurityQuestionResponse>> GetUserSecurity(int userId)
        {
            var query = await (from answer in _dbContext.SecurityUsersAnswers
                               join user in _dbContext.Users on answer.UserId equals user.Id into userGroup
                               from user in userGroup.DefaultIfEmpty()
                               join role in _dbContext.Roles on user.RoleId equals role.Id into roleGroup
                               from role in roleGroup.DefaultIfEmpty()
                               join question in _dbContext.SecurityQuestions on answer.QuestionId equals question.Id
                               where user.Id == userId && user.UserStatus == (int)UserStatus.Active
                               select new
                               {
                                   UserId = user.Id,
                                   Status = user.UserStatus,
                                   QuestionId = question.Id,
                                   Question = question.Question,
                                   Answer = answer.Question // Assuming answer.Answer contains the answer
                               }).ToListAsync();

            // Group by UserId and limit to 2 questions per user
            var groupedResult = query
                .GroupBy(x => new { x.UserId, x.Status })
                .Select(g => new UserSecurityQuestionResponse
                {
                    UserId = g.Key.UserId,
                    Status = g.Key.Status,
                    Questions = g.Take(2).Select(q => new SecurityQuestionResponse
                    {
                        QuestionId = q.QuestionId,
                        Question = q.Question,
                        Answer = q.Answer
                    }).ToList()
                }).ToList();

            return groupedResult;
        }

        public async Task<UserResponse> GetUser(int Id)
        {
            var query = await (from u in _dbContext.Users
                               join r in _dbContext.Roles on u.RoleId equals r.Id into roleGroup
                               from role in roleGroup.DefaultIfEmpty()
                               select new UserResponse
                               {
                                   Id = u.Id,
                                   FirstName = u.FirstName,
                                   LastName = u.LastName,
                                   Username = u.Username,
                                   UserId = u.UserId,
                                   PhoneNumber = u.PhoneNumber,
                                   Email = u.Email,
                                   ImageUrl = u.ImageUrl,
                                   LanguageId = u.LanguageId,
                                   RoleId = u.RoleId,
                                   Password = u.Password,
                                   Position = u.Position,
                                   UserStatus = u.UserStatus,
                                   Role = role != null ? role.Name : null
                               }).FirstOrDefaultAsync(u => u.Id == Id && u.UserStatus == (int)UserStatus.Active);
            return query;
        }
        public async Task<PaginationResponse> GetAll(int UserId, UserFilterRequest? userFilterRequest)
        {
            var query = from u in _dbContext.Users
                        join r in _dbContext.Roles on u.RoleId equals r.Id into roleGroup
                        from role in roleGroup.DefaultIfEmpty()
                        where u.CreatedBy == UserId
                      && (string.IsNullOrEmpty(userFilterRequest.Search) ||
                      u.FirstName.Contains(userFilterRequest.Search) ||
                      u.LastName.Contains(userFilterRequest.Search))
                        select new UserResponse
                        {
                            Id = u.Id,
                            Username = u.Username,
                            UserId = u.UserId,
                            PhoneNumber = u.PhoneNumber,
                            Email = u.Email,
                            ImageUrl = u.ImageUrl,
                            LanguageId = u.LanguageId,
                            RoleId = u.RoleId,
                            Password = u.Password,
                            Position = u.Position,
                            UserStatus = u.UserStatus,
                            Role = role != null ? role.Name : null
                        };

            var totalRecords = await query.CountAsync();
            var pageSize = userFilterRequest?.PageSize ?? 10;
            var pageNumber = userFilterRequest?.PageNumber ?? 1;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var paginatedData = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                PageSize = pageSize,
                Data = paginatedData
            };
        }
        public async Task<User> GetUserForDropDownList(int UserId)
        {
            return await _dbContext.Users.Where(x => x.CreatedBy == UserId).FirstOrDefaultAsync();
        }
    }
}
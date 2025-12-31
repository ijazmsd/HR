using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.User;
using HR.Shared.Response.Shared;
using HR.Shared.Response.User;
using HR.Shared.Response.UsersSecurityQuestion;

namespace HR.Core.Interface.Repositories
{
    public interface IUserRepository : IAsyncRepository<User>
    {
        Task<string> GetRoleAsync(int? ID);
        Task<List<Role>> GetAllRoles();
        Task<User> GetByUsernameAsync(string Username);
        Task<UserResponse> GetAccountSetting(int UserId);
        Task<User> GetUserById(int UserId);
        Task<User> GetUserByEmail(string Email);
        Task<List<UserSecurityQuestionResponse>> GetUserSecurity(int UserId);
        Task<UserResponse> GetUser(int Id);
        Task<PaginationResponse> GetAll(int UserId, UserFilterRequest userFilterRequest);
        Task<User> GetUserForDropDownList(int UserId);

    }
}

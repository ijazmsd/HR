using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface ISecurityUserRepository : IAsyncRepository<SecurityUsersAnswer>
    {
        //Task<SecurityUsersAnswer> GetUserSecurity(int Id);
        Task<SecurityUsersAnswer> GetQuestionByUserId(int Id,int questionId);
    }
}

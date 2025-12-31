using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.UserPurchased;

namespace HR.Core.Interface.Repositories
{
    public interface IUserPurchasedModuleRepository : IAsyncRepository<UserPurchasedModule>
    {
        Task<List<UserPurchasedModuleResponse>> GetPurchasedModuleByUserID(long UserID, bool? IsExpired = null);

        Task<UserPurchasedModule> GetPurchasedModuleById(int Id);

    }
}

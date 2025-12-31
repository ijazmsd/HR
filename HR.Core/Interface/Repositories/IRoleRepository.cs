using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IRoleRepository : IAsyncRepository<Role>
    {
        Task<Role> GetRoleByName(string Name);
    }
}

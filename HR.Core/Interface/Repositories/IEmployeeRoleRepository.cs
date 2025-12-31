using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.EmployeeRole;

namespace HR.Core.Interface.Repositories
{
    public interface IEmployeeRoleRepository : IAsyncRepository<EmployeeRole>
    {
        Task<List<EmployeeRoleResponse>> GetAll(int UserId);
    }
}

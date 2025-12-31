using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Department;

namespace HR.Core.Interface.Repositories
{
    public interface IDepartmentRepository : IAsyncRepository<Department>
    {
        Task<List<DepartmentResponse>> GetAll(int UserId);
        Task<Department> GetById(int Id);
        Task<List<DepartmentMangerResponse>> GetDepartmentManager(int Id);
    }
}

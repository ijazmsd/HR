using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.EmploymentType;

namespace HR.Core.Interface.Repositories
{
    public interface IEmploymentTypeRepository : IAsyncRepository<EmploymentType>
    {
        Task<List<EmploymentTypeResponse>> GetAll(int UserId);
    }
}

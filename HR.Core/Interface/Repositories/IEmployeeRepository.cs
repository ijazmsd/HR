using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Employee;
using HR.Shared.Response.Shared;

namespace HR.Core.Interface.Repositories
{
    public interface IEmployeeRepository : IAsyncRepository<Employee>
    {
        Task<PaginationResponse> GetAll(int UserId, EmployeeFilterRequest? employeeFilterRequest);
        Task<List<EmployeeDropdwonListResponse>> GetAllForDropdownlist();

        Task<EmployeeResponse> GetById(int EmployeeId);
        Task<Employee> GetEmployeeById(int EmployeeId);

    }
}

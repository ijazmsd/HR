using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Request.Employee;
using HR.Shared.Response.Employee;
using HR.Shared.Response.Shared;
using HR.Shared.Response.TeamEmployee;

namespace HR.Core.Interface.Repositories
{
    public interface ITeamEmployeeRepository : IAsyncRepository<TeamEmployee>
    {
        Task<PaginationResponse> GetAll(int UserId, EmployeeFilterRequest? employeeFilterRequest);
        Task<TeamEmployeeDetailResponse> GetById(long Id);
        Task<TeamEmployee> GetExistingTeamEmployee(long teamId, int employeeId);
        Task<PaginationResponse> GetUnclassifiedEmployees(int UserId,EmployeeFilterRequest employeeFilterRequest);
        Task<List<UnclassifiedEmployeesResponse>> GetTeamLeads(int UserId);

    }
}

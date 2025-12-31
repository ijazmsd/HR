using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Gender;

namespace HR.Core.Interface.Repositories
{
    public interface IGenderRepository : IAsyncRepository<Gender>
    {
        Task<List<GenderResponse>> GetAll(int userId);
    }
}

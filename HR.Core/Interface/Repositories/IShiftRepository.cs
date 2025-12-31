using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Shift;

namespace HR.Core.Interface.Repositories
{
    public interface IShiftRepository : IAsyncRepository<Shift>
    {
       Task<List<ShiftResponse>> GetAll(int UserId);
    }
}

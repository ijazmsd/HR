using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Nationality;

namespace HR.Core.Interface.Repositories
{
    public interface INationalityRepository:IAsyncRepository<Nationality>
    {
        Task<List<NationalityResponse>> GetAll(int UserId);
        Task<Nationality> GetById(int Id);
    }
}

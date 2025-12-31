using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Industry;

namespace HR.Core.Interface.Repositories
{
    public interface IIndustryRepository : IAsyncRepository<Industry>
    {
        Task<List<IndustryResponse>> GetIndustry();
    }
}
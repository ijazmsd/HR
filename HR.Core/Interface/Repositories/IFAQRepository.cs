using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.FAQ;

namespace HR.Core.Interface.Repositories
{
    public interface IFAQRepository : IAsyncRepository<FAQ>
    {
        Task<List<FAQResponse>> GetAll(int ModuleId);
        Task<FAQ> GetById(int Id);
    }
}

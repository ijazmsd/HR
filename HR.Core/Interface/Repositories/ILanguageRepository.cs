using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Language;

namespace HR.Core.Interface.Repositories
{
    public interface ILanguageRepository : IAsyncRepository<Languages>
    {
        Task<List<LanguageResponse>> GetAll(int UserId);
    }
}

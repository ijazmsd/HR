using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Translation;

namespace HR.Core.Interface.Repositories
{
    public interface ITranslationRepository : IAsyncRepository<Translation>
    {
        Task<List<TranslationResponse>> GetAll();
        Task<TranslationResponse> GetById(long TranslationId);
    }
}

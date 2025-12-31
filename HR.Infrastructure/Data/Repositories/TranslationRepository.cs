using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.Translation;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class TranslationRepository : EFRepository<Translation>, ITranslationRepository
    {
        private readonly HRDbContext _dbContext;
        public TranslationRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TranslationResponse> GetById(long translationId)
        {
            try
            {
                var translation = await _dbContext.Translations
                    .Where(t => t.ID == translationId)
                    .Select(t => new TranslationResponse
                    {
                        TranslationId = t.ID,
                        Url = t.Url,
                        TranslationKey = t.TranslationKey,
                        TranslationType = t.TranslationType,
                        Value_Ar = t.Value_Ar,
                        Value_En = t.Value_En,
                        ReferenceScreen = t.ReferenceScreen,
                        CreatedDate = t.CreatedDate,
                        ModifiedDate = t.ModifiedDate
                    })
                    .FirstOrDefaultAsync();

                return translation;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<TranslationResponse>> GetAll()
        {
            try
            {
                var translations = await _dbContext.Translations
                    .Where(t => t.Value_Ar != null && t.Value_Ar != "" && t.IsDeleted != true)
                    .OrderByDescending(t => t.CreatedDate)
                    .Select(t => new TranslationResponse
                    {
                        TranslationId = t.ID,
                        Url = t.Url,
                        TranslationKey = t.TranslationKey,
                        TranslationType = t.TranslationType,
                        ReferenceScreen = t.ReferenceScreen,
                        Value_Ar = t.Value_Ar,
                        Value_En = t.Value_En,
                        CreatedDate = t.CreatedDate,
                        ModifiedDate = t.ModifiedDate
                    })
                    .ToListAsync();

                return translations;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public List<TranslationResponse> GetTranslationsSync()
        {
            throw new NotImplementedException();
        }
    }
}

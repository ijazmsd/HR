using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.GeneralSetting;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class GeneralSettingRepository : EFRepository<CrmgeneralSettings>, IGeneralSettingRepository
    {

        private readonly HRDbContext _dbContext;

        public GeneralSettingRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<GeneralSettingResponse> GetAll(int CreatedBy)
        {
            return await _dbContext.GeneralSettings
                .Where(x => x.CreatedBy == CreatedBy)
                .Select(x => new GeneralSettingResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    TimeZoneId = x.TimeZoneId,
                    TimeFormat = x.TimeFormat,
                    LanguageId = x.LanguageId,
                    CareerSiteManagerId = x.CareerSiteManagerId,
                    IndustryId = x.IndustryId,
                    Status = x.Status
                }).FirstOrDefaultAsync();
        }

        public async Task<CrmgeneralSettings> GetById(int Id)
        {
            return await _dbContext.GeneralSettings.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
    }
}

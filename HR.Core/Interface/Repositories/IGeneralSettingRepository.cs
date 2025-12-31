using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.GeneralSetting;

namespace HR.Core.Interface.Repositories
{
    public interface IGeneralSettingRepository : IAsyncRepository<CrmgeneralSettings>
    {
        Task<GeneralSettingResponse> GetAll(int CreatedBy);
        Task<CrmgeneralSettings> GetById(int CreatedBy);
    }
}

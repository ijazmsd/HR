using HR.Core.Entities;
using HR.Core.Interface.Base;

namespace HR.Core.Interface.Repositories
{
    public interface IEmailMessageRepository:IAsyncRepository<EmailMessage>
    {
        Task<EmailMessage> GetByType(int Type);
    }
}

using HR.Core.Entities;

namespace HR.Core.Interface.Repositories
{
    public interface IExceptionRepository
    {
        Task<AppException> AddAsync(AppException entity);

    }
}

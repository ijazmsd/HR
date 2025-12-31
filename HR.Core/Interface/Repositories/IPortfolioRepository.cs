using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Response.Portfolio;

namespace HR.Core.Interface.Repositories
{
    public interface IPortfolioRepository : IAsyncRepository<Portfolio>
    {
        Task<List<PortfolioResponse>> GetAll(int UserId);
        Task<Portfolio> GetById(int Id);
    }
}

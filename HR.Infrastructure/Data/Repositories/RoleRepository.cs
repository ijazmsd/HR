using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class RoleRepository : EFRepository<Role>, IRoleRepository
    {
        private readonly HRDbContext _coreDbContext;

        public RoleRepository(HRDbContext coreDbContext) : base(coreDbContext)
        {
            _coreDbContext = coreDbContext;
        }
        public async Task<Role> GetRoleByName(string Name)
        {
            var result = _coreDbContext.Roles
                .FirstOrDefaultAsync(a => a.Name.ToLower() == Name.ToLower() && a.RoleStatus == (int)RoleStatus.Active);
            return await result;
        }
    }
}

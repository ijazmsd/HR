using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.ContextFactory.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.ContextFactory
{
    public class HRDbContextFactory : DesignTimeDbContextFactoryBase<HRDbContext>
    {
        protected override HRDbContext CreateNewInstance(DbContextOptions<HRDbContext> options)
        {
            return new HRDbContext(options);
        }

    }
}

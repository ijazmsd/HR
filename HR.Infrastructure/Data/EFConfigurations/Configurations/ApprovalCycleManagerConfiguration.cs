using HR.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class ApprovalCycleManagerConfiguration : IEntityTypeConfiguration<ApprovalCycleManagers>
    {
        public void Configure(EntityTypeBuilder<ApprovalCycleManagers> builder)
        {
            builder.ToTable(nameof(ApprovalCycleManagers));
        }

    }
}

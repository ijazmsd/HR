using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class PerformanceReviewEmployeeConfiguration : IEntityTypeConfiguration<PerformanceReviewEmployee>
    {
        public void Configure(EntityTypeBuilder<PerformanceReviewEmployee> builder)
        {
            builder.ToTable(nameof(PerformanceReviewEmployee), DBSchema.hr.ToString());
        }

    }
}

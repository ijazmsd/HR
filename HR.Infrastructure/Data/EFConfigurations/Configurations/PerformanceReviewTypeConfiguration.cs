using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    internal class PerformanceReviewTypeConfiguration : IEntityTypeConfiguration<PerformanceReviewType>
    {
        public void Configure(EntityTypeBuilder<PerformanceReviewType> builder)
        {
            builder.ToTable(nameof(PerformanceReviewType), DBSchema.hr.ToString());
        }

    }
}

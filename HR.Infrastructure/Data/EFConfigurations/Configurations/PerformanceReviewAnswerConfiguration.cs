using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class PerformanceReviewAnswerConfiguration : IEntityTypeConfiguration<PerformanceReviewAnswer>
    {
        public void Configure(EntityTypeBuilder<PerformanceReviewAnswer> builder)
        {
            builder.ToTable(nameof(PerformanceReviewAnswer), DBSchema.hr.ToString());
        }

    }
}

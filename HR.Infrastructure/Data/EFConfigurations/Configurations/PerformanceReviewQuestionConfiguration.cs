using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class PerformanceReviewQuestionConfiguration : IEntityTypeConfiguration<PerformanceReviewQuestion>
    {
        public void Configure(EntityTypeBuilder<PerformanceReviewQuestion> builder)
        {
            builder.ToTable(nameof(PerformanceReviewQuestion), DBSchema.hr.ToString());
        }

    }
}

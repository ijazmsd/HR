using HR.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class FeatureApprovalConfiguration : IEntityTypeConfiguration<FeaturesApprovals>
    {
        public void Configure(EntityTypeBuilder<FeaturesApprovals> builder)
        {
            builder.ToTable(nameof(FeaturesApprovals));
        }

    }
}

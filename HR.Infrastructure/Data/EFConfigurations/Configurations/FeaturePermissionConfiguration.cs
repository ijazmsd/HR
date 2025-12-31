using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class FeaturesPermissionConfiguration : IEntityTypeConfiguration<FeaturesPermissions>
    {
        public void Configure(EntityTypeBuilder<FeaturesPermissions> builder)
        {
            builder.ToTable(nameof(FeaturesPermissions));
        }

    }
}

using HR.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class GeneralSettingConfiguration : IEntityTypeConfiguration<CrmgeneralSettings>
    {
        public void Configure(EntityTypeBuilder<CrmgeneralSettings> builder)
        {
            builder.ToTable(nameof(CrmgeneralSettings));
        }

    }
}

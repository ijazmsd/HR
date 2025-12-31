using HR.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class NotificationSettingConfiguration : IEntityTypeConfiguration<NotificationsSetting>
    {
        public void Configure(EntityTypeBuilder<NotificationsSetting> builder)
        {
            builder.ToTable(nameof(NotificationsSetting));
        }

    }
}

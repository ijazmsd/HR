using HR.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using HR.Shared.Enum;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class TeamEmployeeConfiguration : IEntityTypeConfiguration<TeamEmployee>
    {
        public void Configure(EntityTypeBuilder<TeamEmployee> builder)
        {
            builder.ToTable(nameof(TeamEmployee), DBSchema.hr.ToString());
        }

    }
}

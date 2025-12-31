using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class TicketFollowerConfiguration : IEntityTypeConfiguration<TicketFollower>
    {
        public void Configure(EntityTypeBuilder<TicketFollower> builder)
        {
            builder.ToTable(nameof(TicketFollower), DBSchema.hr.ToString());
        }

    }
}

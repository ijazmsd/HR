using HR.Core.Entities;
using HR.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.Infrastructure.Data.EFConfigurations.Configurations
{
    public class TicketCommentAttachmentConfiguration : IEntityTypeConfiguration<TicketCommentAttachment>
    {
        public void Configure(EntityTypeBuilder<TicketCommentAttachment> builder)
        {
            builder.ToTable(nameof(TicketCommentAttachment), DBSchema.hr.ToString());
        }

    }
}

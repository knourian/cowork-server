using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Notifications.Entities;

namespace CoWork.Infrastructure.Persistence.Notifications.Configurations;
public class OutboxEventConfiguration : IEntityTypeConfiguration<OutboxEvent>
{
    public void Configure(EntityTypeBuilder<OutboxEvent> builder)
    {
        builder.ToTable("OutboxEvents", Schemas.Notification);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.Payload)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.Priority)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.ProcessedAt)
            .IsRequired(false);

        builder.Property(e => e.ErrorMessage)
            .HasMaxLength(1000);

        builder.HasIndex(e => e.Status)
            .HasDatabaseName("IX_OutboxEvent_Status");

        builder.HasIndex(e => e.Priority)
            .HasDatabaseName("IX_OutboxEvent_Priority");
    }
}

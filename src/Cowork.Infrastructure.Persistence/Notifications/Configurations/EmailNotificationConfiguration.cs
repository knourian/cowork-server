using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Notifications.Entities;

namespace CoWork.Infrastructure.Persistence.Notifications.Configurations;
public class EmailNotificationConfiguration : IEntityTypeConfiguration<EmailNotification>
{
    public void Configure(EntityTypeBuilder<EmailNotification> builder)
    {
        builder.ToTable("EmailNotifications", Schemas.Notification);

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Recipient)
            .IsRequired()
            .HasMaxLength(255); // Email address typically fits within 255 characters

        builder.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Body)
            .IsRequired()
            .HasColumnType("nvarchar(MAX)");

        builder.Property(x => x.Template)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Priority)
            .IsRequired();

        builder.Property(x => x.IsHtml)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()"); // Default value is the current timestamp

        // Indexes for better query performance
        builder.HasIndex(x => x.Recipient);
        builder.HasIndex(x => x.Priority);
    }
}
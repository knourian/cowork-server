using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class MeetingRoomConfiguration : IEntityTypeConfiguration<MeetingRoom>
{
    private const string TableName = "MeetingRooms";
    public void Configure(EntityTypeBuilder<MeetingRoom> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(128);
        builder.Property(x => x.Description).IsRequired(false).HasMaxLength(500);
        builder.Property(x => x.DailyStartTime).IsRequired();
        builder.Property(x => x.DailyEndTime).IsRequired();
        builder.Property(x => x.MaxBookingDurationMinutes).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.BasePricePerHour)
            .IsRequired()
            .HasColumnType("decimal(12,0)");

        builder.HasMany(x => x.Attributes)
               .WithOne(x => x.Room)
               .HasForeignKey(x => x.RoomId);

        builder.HasMany(x => x.Images)
            .WithOne(x => x.Room)
            .HasForeignKey(x => x.RoomId);
    }
}
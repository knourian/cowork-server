using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class RoomImageConfiguration : IEntityTypeConfiguration<RoomImage>
{
    private const string TableName = "RoomImages";
    public void Configure(EntityTypeBuilder<RoomImage> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Url).IsRequired().HasMaxLength(512);
        builder.Property(x => x.Order).IsRequired().HasDefaultValue(0);
        builder.HasOne(x => x.Room)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.RoomId);
    }
}